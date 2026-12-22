/**
 * Session helpers for the header of a DiGi web host (gis.digiproject.uk, digi.digiproject.uk).
 *
 * Owned by DiGi.User.WebAPI.UI and copied into each host by a build target: edit it there, never in a host's
 * wwwroot. The host's layout supplies the elements looked up by id below (gis-user-login, gis-user-toggle,
 * gis-user-menu, gis-user-name, gis-user-email, gis-user-logout), its sign-in view the form ones
 * (gis-login-error, gis-login-submit) and its settings view the settings ones (gis-settings-email,
 * gis-settings-status, gis-settings-submit).
 *
 * The session token is not here, and cannot be: it lives in an HttpOnly cookie written by this
 * application's server, so every function below asks this application's own /user endpoints and lets the
 * server present the token to the authentication service. Nothing in this file can read, copy or leak the
 * credential, which is the point of keeping it out of the page.
 *
 * Grouped into one object rather than left as loose globals: names such as logout() and
 * refresh() are too general to own at window scope.
 */
const digiUser = (function () {
    'use strict';

    function baseUrl() {
        const base = window.AppBaseUrl || '/';
        return base.endsWith('/') ? base.slice(0, -1) : base;
    }

    /**
     * Whether the header is currently showing a signed-in visitor.
     *
     * Read off the header the server rendered rather than guessed at in script - the page cannot see the
     * cookie that decides it.
     *
     * @returns {boolean} True when a session is being shown.
     */
    function isLoggedIn() {
        const toggle = document.getElementById('gis-user-toggle');
        return !!toggle && !toggle.hidden;
    }

    /**
     * Swaps the header back to its signed-out form.
     *
     * Both forms are rendered by the layout with one of them hidden, so this only changes which is visible
     * and never builds markup.
     */
    function signOut() {
        const login = document.getElementById('gis-user-login');
        const toggle = document.getElementById('gis-user-toggle');
        const menu = document.getElementById('gis-user-menu');

        if (menu) {
            menu.hidden = true;
        }

        if (toggle) {
            toggle.hidden = true;
            toggle.setAttribute('aria-expanded', 'false');
        }

        if (login) {
            login.hidden = false;
        }
    }

    /**
     * Exchanges credentials for a session.
     *
     * The property names are the wire contract of this application's login action - they must match
     * UserLoginParameter. Only success or failure comes back: which part of the credential was wrong is
     * deliberately not knowable here.
     *
     * @param {string} email - The e-mail address identifying the account.
     * @param {string} password - The password submitted for the account.
     * @returns {Promise<{succeeded: boolean, limited: boolean, unavailable: boolean, retryAfterSeconds: number|null}>} Whether the session was established, whether the service refused the attempt because of its limit, whether the relay or the service failed (a 5xx) rather than refused, and how many seconds the limit named.
     */
    async function signIn(email, password) {
        const response = await fetch(`${baseUrl()}/user/login`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ Email: email, Password: password })
        });

        if (response.status === 429) {
            return { succeeded: false, limited: true, unavailable: false, retryAfterSeconds: retryAfterSeconds(response) };
        }

        return { succeeded: response.ok, limited: false, unavailable: response.status >= 500, retryAfterSeconds: null };
    }

    /**
     * The wait a 429 named, in whole seconds, or null when it named none this page can show.
     *
     * The service sends the number of seconds; a date form is not something this page can count down, so it is
     * reported as no number rather than misread as one.
     *
     * @param {Response} response - The answer of the sign-in request.
     * @returns {number|null} The seconds to wait, or null.
     */
    function retryAfterSeconds(response) {
        const value = Number(response.headers.get('Retry-After'));
        return Number.isFinite(value) && value > 0 ? Math.ceil(value) : null;
    }

    /**
     * Options of a POST that carries no data: an empty JSON object.
     *
     * The server's POST actions accept application/json only - the CSRF defence that stands in for an
     * antiforgery token, since an HTML form cannot send that content type (UserController in DiGi.User.WebAPI.UI).
     *
     * @returns {RequestInit} The fetch options.
     */
    function jsonPost() {
        return { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: '{}' };
    }

    /**
     * Carries the session forward by asking the server to exchange the presented token for a new one.
     *
     * @returns {Promise<boolean>} True when the session was renewed.
     */
    async function refresh() {
        const response = await fetch(`${baseUrl()}/user/session/refresh`, jsonPost());
        return response.ok;
    }

    /**
     * Ends the session.
     *
     * The server clears the cookie and asks the authentication service to revoke the token; the header is
     * swapped back either way. If the request itself could not be made the cookie is still there and a
     * reload will show the session again - which is honest, and the token expires by itself within the hour.
     */
    async function logout() {
        try {
            await fetch(`${baseUrl()}/user/logout`, jsonPost());
        } catch (error) {
            console.error('Error signing out:', error);
        }

        signOut();
    }

    /**
     * Performs a request that needs the session, retrying once through a refresh if the token is spent.
     *
     * One retry and no more. A token that has already expired cannot be refreshed - the service issues the
     * new one for the identity carried by the old - so after an hour away, or after the service restarts and
     * regenerates its signing key, both calls answer 401. Signing out is then the correct outcome, not a
     * fault worth retrying.
     *
     * @param {string} url - The URL to request.
     * @param {Object} [options] - Fetch options.
     * @returns {Promise<Response>} The response, after at most one refresh and retry.
     */
    async function fetchWithAuth(url, options) {
        const response = await fetch(url, options);
        if (response.status !== 401) {
            return response;
        }

        const refreshed = await refresh();
        if (!refreshed) {
            signOut();
            return response;
        }

        const response_Retry = await fetch(url, options);
        if (response_Retry.status === 401) {
            signOut();
        }

        return response_Retry;
    }

    /**
     * Reads the stored record of the signed-in visitor.
     *
     * A signed-out visitor is answered with 204 rather than an error, so absence and failure both come back
     * as null and neither is worth reporting on a page that is otherwise working.
     *
     * @returns {Promise<Object|null>} The user record, or null when there is none.
     */
    async function getUser() {
        let response;

        try {
            response = await fetchWithAuth(`${baseUrl()}/user/me`, { method: 'GET' });
        } catch (error) {
            console.error('Error reading the signed-in user:', error);
            return null;
        }

        if (response.status === 204 || !response.ok) {
            return null;
        }

        try {
            const data = await response.json();

            // A single DiGi object is serialized as a one element collection by some endpoints and on its own
            // by others, so both shapes are accepted rather than assuming which one this build answers with.
            return Array.isArray(data) ? (data[0] || null) : data;
        } catch (error) {
            return null;
        }
    }

    async function fillIdentity() {
        const user = await getUser();

        // No record means the cookie was there but the service would not accept it: the session is already
        // over and fetchWithAuth has swapped the header back, so there is nothing left to show.
        if (!user) {
            return;
        }

        showIdentity(user);
    }

    /**
     * Writes a user record into the header's profile menu: the name on the first line, the e-mail under it.
     *
     * @param {Object} user - The user record (Email, FirstName, LastName).
     */
    function showIdentity(user) {
        const nameElement = document.getElementById('gis-user-name');
        const emailElement = document.getElementById('gis-user-email');

        const email = (user.Email || '').trim();
        const name = [user.FirstName, user.LastName].map(part => (part || '').trim()).filter(part => part.length > 0).join(' ');

        // Only the e-mail is required of a user record, so an account may carry no name at all. The e-mail then
        // moves up to the primary line and the secondary line is dropped, rather than repeating the same address
        // underneath itself. Whitespace-only names count as absent - a name of " " would otherwise blank the line.
        // textContent, never innerHTML: both values come from the user record in the database.
        if (nameElement) {
            nameElement.textContent = name || email;
        }

        if (emailElement) {
            emailElement.textContent = name ? email : '';
            emailElement.hidden = !name || !email;
        }
    }

    /**
     * Wires the header session control: the profile menu fills itself the first time it is opened, and the
     * log out item ends the session.
     *
     * The identity is fetched on first open rather than on load, so a signed-in visitor browsing the site
     * does not pay for a request per page to fill a menu they may never open.
     */
    function setupHeader() {
        const logoutLink = document.getElementById('gis-user-logout');
        if (logoutLink) {
            logoutLink.addEventListener('click', function (event) {
                event.preventDefault();
                logout();
            });
        }

        const toggle = document.getElementById('gis-user-toggle');
        if (!toggle) {
            return;
        }

        let filled = false;
        toggle.addEventListener('click', function () {
            if (filled) {
                return;
            }

            filled = true;
            fillIdentity();
        });
    }

    /**
     * Wires the sign-in form: submits the credentials, then either returns to the page the visitor came from
     * or shows the one failure message.
     *
     * @param {string} formId - The id of the sign-in form.
     */
    function setupLoginForm(formId) {
        const form = document.getElementById(formId);
        if (!form) {
            return;
        }

        const errorElement = document.getElementById('gis-login-error');
        const submitButton = document.getElementById('gis-login-submit');

        form.addEventListener('submit', async function (event) {
            event.preventDefault();

            const emailInput = form.elements['email'];
            const passwordInput = form.elements['password'];

            if (errorElement) {
                errorElement.hidden = true;
            }

            if (submitButton) {
                submitButton.disabled = true;
            }

            let signInResult = { succeeded: false, limited: false, unavailable: false, retryAfterSeconds: null };

            try {
                signInResult = await signIn(emailInput ? emailInput.value : '', passwordInput ? passwordInput.value : '');
            } catch (error) {
                console.error('Error signing in:', error);
                signInResult = { succeeded: false, limited: false, unavailable: true, retryAfterSeconds: null };
            }

            if (submitButton) {
                submitButton.disabled = false;
            }

            if (signInResult.succeeded) {
                window.location.assign(form.dataset.returnUrl || window.AppBaseUrl || '/');
                return;
            }

            // One message for every refusal, and one more for the limit. A wrong password, an unknown address and
            // an account with no stored credential stay one answer by design, and saying more would tell anyone
            // probing which addresses exist. The limit's message names the wait the service gave, and it reads the
            // same for an account that exists and one that does not - the service answers 429 the same way for
            // both, so this page cannot tell them apart either. Nothing here says the account is locked: the
            // limit counts attempts, and a correct password still signs in while it applies
            // (DiGi-Organization/DiGi.User.WebAPI#6). A 5xx is not a refusal: the relay or the service failed,
            // and blaming the address and password for it hid an outage (DiGi-Organization/DiGi.User.WebAPI.UI#18).
            if (passwordInput) {
                passwordInput.value = '';
            }

            if (errorElement) {
                errorElement.textContent = signInResult.limited
                    ? (signInResult.retryAfterSeconds !== null
                        ? `Too many attempts. Try again in ${signInResult.retryAfterSeconds} seconds.`
                        : 'Too many attempts. Try again later.')
                    : signInResult.unavailable
                        ? 'Sign-in is unavailable right now. Try again later.'
                        : 'Sign in failed. Check your e-mail address and password.';
                errorElement.hidden = false;
            }
        });
    }

    /**
     * Wires the settings form: fills it from the signed-in visitor's record, then saves the first and last
     * name and shows the stored result, in the form and in the header.
     *
     * The property names are the wire contract of this application's settings action - they must match
     * UserSettingsParameter. A visitor whose session is over is sent to the sign-in page, which returns here.
     *
     * @param {string} formId - The id of the settings form.
     */
    function setupSettingsForm(formId) {
        const form = document.getElementById(formId);
        if (!form) {
            return;
        }

        const statusElement = document.getElementById('gis-settings-status');
        const submitButton = document.getElementById('gis-settings-submit');
        const emailElement = document.getElementById('gis-settings-email');
        const firstNameInput = form.elements['firstName'];
        const lastNameInput = form.elements['lastName'];

        const showStatus = function (text, isError) {
            if (!statusElement) {
                return;
            }

            statusElement.textContent = text;
            statusElement.classList.toggle('text-danger', !!isError);
            statusElement.hidden = !text;
        };

        const signInAgain = function () {
            const returnUrl = window.location.pathname + window.location.search;
            window.location.assign(`${baseUrl()}/login?returnUrl=${encodeURIComponent(returnUrl)}`);
        };

        // value, never innerHTML: the names come from the user record in the database.
        const fill = function (user) {
            if (firstNameInput) {
                firstNameInput.value = user.FirstName || '';
            }

            if (lastNameInput) {
                lastNameInput.value = user.LastName || '';
            }

            if (emailElement) {
                emailElement.textContent = user.Email || '';
            }
        };

        const setBusy = function (busy) {
            if (submitButton) {
                submitButton.disabled = busy;
            }

            form.setAttribute('aria-busy', busy ? 'true' : 'false');
        };

        setBusy(true);
        getUser().then(function (user) {
            if (!user) {
                signInAgain();
                return;
            }

            fill(user);
            setBusy(false);
        });

        form.addEventListener('submit', async function (event) {
            event.preventDefault();

            showStatus('', false);
            setBusy(true);

            let response = null;

            try {
                response = await fetchWithAuth(`${baseUrl()}/user/settings`, {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({
                        FirstName: firstNameInput ? firstNameInput.value : '',
                        LastName: lastNameInput ? lastNameInput.value : ''
                    })
                });
            } catch (error) {
                console.error('Error saving settings:', error);
            }

            setBusy(false);

            if (response && response.ok) {
                let user = null;

                try {
                    const data = await response.json();
                    user = Array.isArray(data) ? (data[0] || null) : data;
                } catch (error) {
                    user = null;
                }

                if (user) {
                    fill(user);
                    showIdentity(user);
                }

                showStatus('Saved.', false);
                return;
            }

            const status = response ? response.status : 0;

            if (status === 401) {
                signInAgain();
                return;
            }

            if (status === 400) {
                showStatus('A name can be at most ' + (firstNameInput ? firstNameInput.maxLength : 100) + ' characters and cannot contain line breaks or tabs.', true);
                return;
            }

            // TODO [UserSettingsDeployed]: until api.digiproject.uk serves POST /user/settings (DiGi.User.WebAPI),
            // the relay answers 404 and this says why instead of a bare failure. Remove this branch once
            // GET https://api.digiproject.uk/information/endpoints?includeignored=true lists user/settings.
            if (status === 404) {
                showStatus('Changing settings is not available yet.', true);
                return;
            }

            if (status === 503) {
                showStatus('The user service is unavailable. Try again later.', true);
                return;
            }

            showStatus('Saving failed. Try again later.', true);
        });
    }

    /**
     * Wires the personal access token section of the settings page: lists the visitor's active tokens, creates
     * one (showing its secret this once), and revokes one.
     *
     * A personal access token lets a script or an AI model read data as the visitor without the one-hour
     * session, for the scope the card's choice sends: gis.ortoarea.read for the Orto Data area label export,
     * node.read for the visitor's machines, their specifications and fit, jobs, workflows and events (never
     * events of severity Security). The property names are the
     * wire contract of this application's relay - UserAccessTokenParameter and UserAccessTokenRevokeParameter.
     * Every value from the service is written with textContent or value, never innerHTML.
     *
     * @param {string} sectionId - The id of the element holding the token section.
     */
    function setupAccessTokens(sectionId) {
        const section = document.getElementById(sectionId);
        if (!section) {
            return;
        }

        const form = section.querySelector('form');
        const listElement = section.querySelector('[data-role="list"]');
        const emptyElement = section.querySelector('[data-role="empty"]');
        const statusElement = section.querySelector('[data-role="status"]');
        const secretPanel = section.querySelector('[data-role="secret"]');
        const secretInput = section.querySelector('[data-role="secret-value"]');
        const copyButton = section.querySelector('[data-role="copy"]');
        const submitButton = form ? form.querySelector('button[type="submit"]') : null;

        const showStatus = function (text, isError) {
            if (!statusElement) {
                return;
            }

            statusElement.textContent = text;
            statusElement.classList.toggle('text-danger', !!isError);
            statusElement.hidden = !text;
        };

        const signInAgain = function () {
            const returnUrl = window.location.pathname + window.location.search;
            window.location.assign(`${baseUrl()}/login?returnUrl=${encodeURIComponent(returnUrl)}`);
        };

        const failure = function (status, what) {
            if (status === 401) {
                signInAgain();
                return;
            }

            // TODO [UserAccessTokensDeployed]: until api.digiproject.uk serves /user/accesstokens (DiGi.User.WebAPI),
            // the relay answers 404 and this says why instead of a bare failure. Remove this branch once
            // GET https://api.digiproject.uk/user/accesstokens answers 401 (not 404) without a token.
            if (status === 404 && what !== 'revoke') {
                showStatus('Access tokens are not available yet.', true);
                return;
            }

            if (status === 503) {
                showStatus('The user service is unavailable. Try again later.', true);
                return;
            }

            const messages = {
                400: 'Give the token a name of up to 100 characters (no line breaks), a lifetime from the list and a scope from the list.',
                404: 'That token was already revoked.',
                409: 'You already hold the most tokens allowed. Revoke one first.'
            };

            showStatus(messages[status] || `The tokens could not be ${what === 'list' ? 'read' : what === 'create' ? 'created' : 'revoked'} (status ${status}).`, true);
        };

        const formatDate = function (value) {
            const date = new Date(value);
            return Number.isNaN(date.getTime()) ? '' : date.toLocaleDateString(undefined, { year: 'numeric', month: 'short', day: 'numeric' });
        };

        const render = function (tokens) {
            if (!listElement) {
                return;
            }

            listElement.replaceChildren();
            for (const token of tokens) {
                const item = document.createElement('li');
                item.className = 'gis-token-item';

                const text = document.createElement('span');
                const name = document.createElement('strong');
                name.textContent = token.Name || '(no name)';
                text.appendChild(name);
                text.appendChild(document.createTextNode(` - ${token.Scope || ''}, expires ${formatDate(token.ExpiresAt)}`));
                item.appendChild(text);

                const revokeButton = document.createElement('button');
                revokeButton.type = 'button';
                revokeButton.className = 'gis-button';
                revokeButton.textContent = 'Revoke';
                revokeButton.addEventListener('click', function () {
                    revoke(token.Id, token.Name, revokeButton);
                });
                item.appendChild(revokeButton);

                listElement.appendChild(item);
            }

            if (emptyElement) {
                emptyElement.hidden = tokens.length !== 0;
            }
        };

        const load = async function () {
            let response = null;
            try {
                response = await fetchWithAuth(`${baseUrl()}/user/accesstokens`, { method: 'GET' });
            } catch (error) {
                console.error('Error reading access tokens:', error);
            }

            if (response && response.ok) {
                let tokens = [];
                try {
                    const data = await response.json();
                    tokens = Array.isArray(data) ? data : [];
                } catch (error) {
                    tokens = [];
                }

                render(tokens);
                return;
            }

            failure(response ? response.status : 0, 'list');
        };

        const revoke = async function (id, name, button) {
            if (!window.confirm(`Revoke the token "${name || ''}"? Anything using it stops working at once.`)) {
                return;
            }

            showStatus('', false);
            button.disabled = true;

            let response = null;
            try {
                response = await fetchWithAuth(`${baseUrl()}/user/accesstokens/revoke`, {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ Id: id })
                });
            } catch (error) {
                console.error('Error revoking access token:', error);
            }

            button.disabled = false;

            if (response && response.ok) {
                showStatus('Token revoked.', false);
                await load();
                return;
            }

            failure(response ? response.status : 0, 'revoke');
        };

        if (copyButton && secretInput) {
            copyButton.addEventListener('click', async function () {
                // The asynchronous clipboard API is refused when the document is not focused, in an embedded
                // browser or outside a secure context. Selecting the field alone copies nothing, so the refusal
                // falls back to the synchronous copy of the selected field, still inside the click.
                let copied = false;
                if (navigator.clipboard && navigator.clipboard.writeText) {
                    try {
                        await navigator.clipboard.writeText(secretInput.value);
                        copied = true;
                    } catch (error) {
                        copied = false;
                    }
                }

                if (!copied) {
                    secretInput.focus();
                    secretInput.select();
                    secretInput.setSelectionRange(0, secretInput.value.length);
                    try {
                        copied = document.execCommand('copy');
                    } catch (error) {
                        copied = false;
                    }
                }

                copyButton.textContent = copied ? 'Copied' : 'Copy';
                showStatus(copied
                    ? 'Token copied to the clipboard.'
                    : 'The browser did not allow copying. The token is selected: press Ctrl+C (Cmd+C on a Mac).', !copied);
            });
        }

        if (form) {
            form.addEventListener('submit', async function (event) {
                event.preventDefault();

                showStatus('', false);
                if (submitButton) {
                    submitButton.disabled = true;
                }

                const nameInput = form.elements['tokenName'];
                const daysInput = form.elements['tokenDays'];
                const scopeInput = form.elements['tokenScope'];

                let response = null;
                try {
                    response = await fetchWithAuth(`${baseUrl()}/user/accesstokens`, {
                        method: 'POST',
                        headers: { 'Content-Type': 'application/json' },
                        body: JSON.stringify({
                            Name: nameInput ? nameInput.value : '',
                            Days: daysInput ? Number(daysInput.value) : null,
                            Scope: scopeInput ? scopeInput.value : null
                        })
                    });
                } catch (error) {
                    console.error('Error creating access token:', error);
                }

                if (submitButton) {
                    submitButton.disabled = false;
                }

                if (response && response.ok) {
                    let secret = '';
                    try {
                        const data = await response.json();
                        secret = data && typeof data.Token === 'string' ? data.Token : '';
                    } catch (error) {
                        secret = '';
                    }

                    if (secretPanel && secretInput) {
                        secretInput.value = secret;
                        secretPanel.hidden = false;
                        if (copyButton) {
                            copyButton.textContent = 'Copy';
                        }
                    }

                    if (nameInput) {
                        nameInput.value = '';
                    }

                    showStatus('Token created. Copy it now - it is not shown again.', false);
                    await load();
                    return;
                }

                failure(response ? response.status : 0, 'create');
            });
        }

        load();
    }

    // Sliding session. The service issues a token that lives one hour and can only be exchanged while it is
    // still valid, so waiting for the first 401 (fetchWithAuth) makes the one hour a hard limit from sign-in.
    // Instead the token is exchanged shortly before it expires, but only for a visitor who has been active
    // recently: an abandoned tab is allowed to run out. Both values are milliseconds.
    const refreshLeadTime = 10 * 60 * 1000;
    const activeWindow = 30 * 60 * 1000;
    let lastActivity = Date.now();
    let refreshTimer = null;
    let expiresAt = null;

    /**
     * Reads when the current token expires, from the server's introspection of the session cookie.
     *
     * @returns {Promise<number|null>} The expiry as milliseconds since the epoch, or null when there is no readable session.
     */
    async function readExpiresAt() {
        try {
            const response = await fetch(`${baseUrl()}/user/session`, { method: 'GET' });
            if (response.status === 204 || !response.ok) {
                return null;
            }

            let data = await response.json();
            data = Array.isArray(data) ? data[0] : data;
            const value = data ? (data.ExpiresAt || data.expiresAt) : null;
            const time = value ? Date.parse(value) : NaN;
            return Number.isNaN(time) ? null : time;
        } catch (error) {
            return null;
        }
    }

    /**
     * Exchanges the token when it is within the lead time of expiring and the visitor has been active, then
     * schedules the next check. A refused exchange is left to fetchWithAuth, which signs out on the next 401.
     */
    async function keepAlive() {
        if (!isLoggedIn()) {
            return;
        }

        if (expiresAt === null) {
            expiresAt = await readExpiresAt();
        }

        if (expiresAt === null) {
            return;
        }

        const due = expiresAt - refreshLeadTime;
        const active = Date.now() - lastActivity < activeWindow;

        if (Date.now() >= due && active && Date.now() < expiresAt) {
            if (await refresh()) {
                expiresAt = await readExpiresAt();
            } else {
                return;
            }
        }

        scheduleKeepAlive();
    }

    function scheduleKeepAlive() {
        window.clearTimeout(refreshTimer);

        if (expiresAt === null) {
            return;
        }

        // Wake at the refresh point, or again in a minute when that has passed without the visitor being active,
        // so that returning to the tab inside the token's last minutes still renews it.
        const wait = Math.max(expiresAt - refreshLeadTime - Date.now(), 60 * 1000);
        refreshTimer = window.setTimeout(keepAlive, wait);
    }

    function setupKeepAlive() {
        const markActive = function () {
            lastActivity = Date.now();
        };

        ['pointerdown', 'keydown', 'scroll', 'visibilitychange'].forEach(function (name) {
            window.addEventListener(name, markActive, { passive: true });
        });

        keepAlive();
    }

    /* ------------------------------------------------------------------------
       Nodes tab (DiGi-Organization/DiGi.User.WebAPI.UI#4): the digiUser.setup*
       functions below render the machines, the jobs, the activity, the bell and
       the settings of the Nodes tab from this application's own /user/nodes
       relay routes. Every value, text and verdict comes from the server (D63):
       the page formats and displays, it never computes a fit or a status of its
       own. Every value is written with textContent, never innerHTML.
       ------------------------------------------------------------------------ */

    // The labels of the machine status, keyed by the numbers of the server's NodeStatus (DiGi.Node).
    // The numbers are stable - values are added, never renumbered - and each text is the server's own
    // Description value, so the page and the service never disagree about what a machine is doing.
    const nodeStatusTexts = {
        0: 'Unknown',
        1: 'Removed',
        2: 'Pending',
        3: 'Update required',
        4: 'Windows too old',
        5: 'Sandbox check failed',
        6: 'Checking connection',
        7: 'Unavailable, job waiting',
        8: 'Unavailable',
        9: 'Paused',
        10: 'Busy, connection delayed',
        11: 'Busy',
        12: 'Available'
    };

    // The labels of the busy reason (the server's NodeBusyReason Description values), shown with Busy.
    const nodeBusyReasonTexts = {
        1: 'full',
        2: 'another Windows user',
        3: 'low memory',
        4: 'user active',
        5: 'on battery'
    };

    // The labels of the job status (the server's NodeJobStatus Description values).
    const nodeJobStatusTexts = {
        0: 'Unknown',
        1: 'Queued',
        2: 'Claimed',
        3: 'Running',
        4: 'Cancel requested',
        5: 'Interrupted',
        6: 'Awaiting approval',
        10: 'Succeeded',
        11: 'Failed',
        12: 'Canceled',
        13: 'Expired'
    };

    // The marks of a fit verdict (the server's NodeFit): fits, below recommended, below a minimum.
    // The mark and its meaning travel together in the title, so nobody depends on the symbol alone.
    const nodeFitMarks = {
        1: { mark: '\u2713', meaning: 'Fits' },
        2: { mark: '\u26a0', meaning: 'Below recommended' },
        3: { mark: '\u2717', meaning: 'Below a minimum' }
    };

    // The labels of the event categories and actors (the server's NodeEventCategory and NodeEventActor).
    const nodeCategoryTexts = {
        1: 'Security',
        2: 'Decisions',
        3: 'Jobs finished or failed',
        4: 'Jobs interrupted or moved',
        5: 'Machines and updates',
        6: 'Sharing',
        7: 'Information',
        8: 'Operator'
    };

    const nodeActorTexts = {
        0: 'Unknown',
        1: 'You',
        2: 'AI Assistant',
        3: 'Access token',
        4: "Machine's owner",
        5: 'Member',
        6: 'The machine',
        7: 'System',
        8: 'Operator'
    };

    /**
     * Accepts a DiGi result whatever shape it arrived in: a single object, or the one element
     * collection some endpoints wrap one in.
     *
     * @param {*} data - The parsed body.
     * @returns {Object|null} The single object, or null.
     */
    function firstItem(data) {
        return Array.isArray(data) ? (data[0] || null) : data;
    }

    /**
     * Reads one relay route, with the shared failure shape of this file.
     *
     * The request is aborted after 10 seconds, so a broken link never pins a poll (10 §2.3).
     *
     * @param {string} url - The address to read.
     * @returns {Promise<{ok: boolean, status: number, data: Object|null}>} Whether it answered, the status, and the parsed single object.
     */
    async function fetchNodeJson(url) {
        const controller = new AbortController();
        const timer = window.setTimeout(function () { controller.abort(); }, 10 * 1000);

        try {
            const response = await fetchWithAuth(url, { method: 'GET', signal: controller.signal });
            if (!response.ok) {
                return { ok: false, status: response.status, data: null };
            }

            return { ok: true, status: response.status, data: firstItem(await response.json()) };
        } catch (error) {
            console.error('Error reading the Nodes tab:', error);
            return { ok: false, status: 0, data: null };
        } finally {
            window.clearTimeout(timer);
        }
    }

    /**
     * Posts one relay write, with the shared failure shape of this file.
     *
     * The property names of the body are the wire contract of this application's relay actions -
     * they must match the UserNode*Parameter classes - and travel as they are named there.
     *
     * @param {string} url - The address to post to.
     * @param {Object} body - The body.
     * @returns {Promise<{ok: boolean, status: number, data: Object|null}>} Whether it answered, the status, and the parsed single object.
     */
    async function postNodeJson(url, body) {
        try {
            const response = await fetchWithAuth(url, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(body)
            });

            let data = null;
            if (response.ok) {
                try {
                    data = firstItem(await response.json());
                } catch (error) {
                    data = null;
                }
            }

            return { ok: response.ok, status: response.status, data: data };
        } catch (error) {
            console.error('Error changing the Nodes tab:', error);
            return { ok: false, status: 0, data: null };
        }
    }

    /**
     * Polls one section the way 10 §2.3 asks: the next round starts only when the previous one
     * finished, nothing runs while the tab is hidden, and after two failures in a row the section
     * says "Reconnecting" and backs off to 30 seconds with the last data kept on screen.
     *
     * @param {HTMLElement} section - The section the status line lives in.
     * @param {number} baseDelayMs - The delay between rounds while things are well.
     * @param {function(): Promise<number|null>} load - Reads and renders one round; answers the delay for the next one, or null when it failed.
     * @returns {{start: function, stop: function}} The poll.
     */
    function createNodePoll(section, baseDelayMs, load) {
        const statusElement = section.querySelector('[data-role="status"]');
        let timer = null;
        let stopped = true;
        let failures = 0;
        let updatedAt = 0;

        function showStatus() {
            if (!statusElement) {
                return;
            }

            if (failures < 2) {
                statusElement.hidden = true;
                statusElement.textContent = '';
                return;
            }

            // The time of the last good answer is shown as it grows ("(updated 40 s ago)"), so the
            // visitor sees the page is stale rather than frozen.
            const seconds = updatedAt === 0 ? 0 : Math.max(1, Math.round((Date.now() - updatedAt) / 1000));
            statusElement.textContent = seconds === 0 ? 'Reconnecting.' : `Reconnecting. (updated ${seconds} s ago)`;
            statusElement.hidden = false;
        }

        async function tick() {
            if (stopped) {
                return;
            }

            let delay = null;
            try {
                delay = await load();
            } catch (error) {
                console.error('Error polling the Nodes tab:', error);
                delay = null;
            }

            if (stopped) {
                return;
            }

            if (delay === null) {
                failures += 1;
            } else {
                failures = 0;
                updatedAt = Date.now();
            }

            showStatus();
            schedule(failures >= 2 ? 30 * 1000 : (delay === null ? baseDelayMs : delay));
        }

        function schedule(delay) {
            window.clearTimeout(timer);
            if (!stopped) {
                timer = window.setTimeout(tick, delay);
            }
        }

        function start() {
            if (!stopped) {
                return;
            }

            stopped = false;
            tick();
        }

        function stop() {
            stopped = true;
            window.clearTimeout(timer);
        }

        document.addEventListener('visibilitychange', function () {
            if (document.visibilityState !== 'visible') {
                window.clearTimeout(timer);
            } else if (!stopped) {
                tick();
            }
        });

        return { start: start, stop: stop };
    }

    /**
     * Formats a memory size the way the machine list reads: "8 GB", "256 GB".
     *
     * @param {number|null} memoryMiB - The size in MiB, or null when the machine could not read it.
     * @returns {string} The formatted size, or "-" for an unread value.
     */
    function formatMemory(memoryMiB) {
        return Number.isFinite(memoryMiB) ? `${Math.round(memoryMiB / 1024)} GB` : '-';
    }

    /**
     * Formats a free disk size: "40 GB free", "1.6 TB free".
     *
     * @param {number|null} diskGiB - The size in GiB, or null when the machine could not read it.
     * @returns {string} The formatted size, or "-" for an unread value.
     */
    function formatDisk(diskGiB) {
        if (!Number.isFinite(diskGiB)) {
            return '-';
        }

        return diskGiB >= 1024 ? `${(diskGiB / 1024).toFixed(1)} TB free` : `${diskGiB} GB free`;
    }

    /**
     * Formats a stored time as the age it has now: "just now", "8 min ago", "3 days ago".
     *
     * @param {string|null} value - An ISO instant, or null.
     * @returns {string} The age, or "-" for a missing time.
     */
    function formatAge(value) {
        const time = value ? Date.parse(value) : NaN;
        if (Number.isNaN(time)) {
            return '-';
        }

        const seconds = Math.max(0, Math.round((Date.now() - time) / 1000));
        if (seconds < 60) {
            return 'just now';
        }

        const minutes = Math.round(seconds / 60);
        if (minutes < 60) {
            return `${minutes} min ago`;
        }

        const hours = Math.round(minutes / 60);
        if (hours < 24) {
            return `${hours} h ago`;
        }

        return `${Math.round(hours / 24)} days ago`;
    }

    /**
     * Makes an identifier for one run request, so a click lost on a slow link never runs twice
     * (the server answers a repeated requestId with the job it already created).
     *
     * @returns {string} A new identifier.
     */
    function newNodeRequestId() {
        if (window.crypto && typeof window.crypto.randomUUID === 'function') {
            return window.crypto.randomUUID();
        }

        return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (character) {
            const random = Math.floor(Math.random() * 16);
            const value = character === 'x' ? random : (random & 0x3) | 0x8;
            return value.toString(16);
        });
    }

    /**
     * Wires the Machines section of the Nodes tab: the specification line under each machine, the
     * live load bar (D108), the details panel with speed, connection, DiGi Node limits and Can run,
     * and Set as default with the Default badge (D58). Polls the machine list every 10 seconds.
     *
     * The section supplies the hooks; the rows are built here. Expected hooks inside sectionId:
     * [data-role="list"] (the rows), [data-role="empty"] (shown when there is no machine yet) and
     * [data-role="status"] (the "Reconnecting" line). All fit verdicts come from the server
     * (GET user/nodes/fit?nodeId=) and are never computed here (D63).
     *
     * @param {string} sectionId - The id of the element holding the machine list.
     */
    function setupNodes(sectionId) {
        const section = document.getElementById(sectionId);
        if (!section) {
            return;
        }

        const listElement = section.querySelector('[data-role="list"]');
        const emptyElement = section.querySelector('[data-role="empty"]');
        if (!listElement) {
            return;
        }

        async function load() {
            const result = await fetchNodeJson(`${baseUrl()}/user/nodes`);
            if (!result.ok) {
                return null;
            }

            const overviews = (result.data && result.data.NodeOverviews) || [];
            listElement.textContent = '';

            for (const overview of overviews) {
                listElement.appendChild(machineRow(overview));
            }

            if (emptyElement) {
                emptyElement.hidden = overviews.length > 0;
            }

            return 10 * 1000;
        }

        function machineRow(overview) {
            const machine = overview.Node || {};
            const specification = machine.Specification;

            const row = document.createElement('div');
            row.className = 'digi-node-row';
            row.setAttribute('data-node-id', machine.Id || '');

            const head = document.createElement('div');
            head.className = 'digi-node-row-head';

            // The display name, with the Windows name in brackets when the two differ.
            const name = document.createElement('span');
            name.className = 'digi-node-name';
            const displayName = (machine.DisplayName || '').trim();
            const machineName = (machine.MachineName || '').trim();
            name.textContent = displayName
                ? (machineName && machineName !== displayName ? `${displayName} (${machineName})` : displayName)
                : (machineName || 'Machine');

            const version = document.createElement('span');
            version.className = 'digi-node-version';
            version.textContent = machine.AppVersion || '-';

            const status = document.createElement('span');
            status.className = 'digi-node-status';
            const dot = document.createElement('span');
            dot.className = 'digi-node-dot';
            dot.setAttribute('data-status', String(overview.Status));
            const statusText = nodeStatusTexts[overview.Status] || 'Unknown';
            status.textContent = overview.Status === 11 && nodeBusyReasonTexts[machine.BusyReason]
                ? `Busy \u2013 ${nodeBusyReasonTexts[machine.BusyReason]}`
                : statusText;
            status.insertBefore(dot, status.firstChild);

            const seen = document.createElement('span');
            seen.className = 'digi-node-seen';
            seen.textContent = formatAge(machine.LastSeenAt);

            head.appendChild(name);
            head.appendChild(version);
            head.appendChild(status);
            head.appendChild(seen);

            if (overview.IsDefault) {
                const badge = document.createElement('span');
                badge.className = 'digi-node-default';
                badge.textContent = 'Default';
                head.appendChild(badge);
            }

            const defaultButton = document.createElement('button');
            defaultButton.type = 'button';
            defaultButton.className = 'gis-button';
            defaultButton.textContent = overview.IsDefault ? 'Remove default' : 'Set as default';
            defaultButton.addEventListener('click', async function () {
                defaultButton.disabled = true;
                const result = await postNodeJson(`${baseUrl()}/user/nodes/default`, { Id: machine.Id, IsDefault: !overview.IsDefault });
                defaultButton.disabled = false;
                if (result.ok) {
                    await load();
                } else if (result.status === 401) {
                    signInAgain();
                }
            });
            head.appendChild(defaultButton);

            const removeButton = document.createElement('button');
            removeButton.type = 'button';
            removeButton.className = 'gis-button text-danger';
            removeButton.textContent = 'Remove';
            removeButton.addEventListener('click', async function () {
                const label = name.textContent;
                if (!window.confirm(`Remove '${label}'? It will stop running jobs immediately and must be connected again to come back.`)) {
                    return;
                }

                removeButton.disabled = true;
                const result = await postNodeJson(`${baseUrl()}/user/nodes/remove`, { Id: machine.Id });
                removeButton.disabled = false;
                if (result.ok) {
                    await load();
                } else if (result.status === 401) {
                    signInAgain();
                }
            });
            head.appendChild(removeButton);

            row.appendChild(head);

            const spec = document.createElement('div');
            spec.className = 'digi-node-spec';
            spec.textContent = specification ? specificationLine(specification, machine) : 'Specification not reported yet';
            row.appendChild(spec);

            row.appendChild(loadBar(overview, machine));

            const detailsButton = document.createElement('button');
            detailsButton.type = 'button';
            detailsButton.className = 'gis-button';
            detailsButton.textContent = 'Details';
            detailsButton.setAttribute('aria-expanded', 'false');

            const detailsPanel = document.createElement('div');
            detailsPanel.className = 'digi-node-details';
            detailsPanel.hidden = true;

            let detailsLoaded = false;
            detailsButton.addEventListener('click', async function () {
                const open = detailsPanel.hidden;
                detailsPanel.hidden = !open;
                detailsButton.setAttribute('aria-expanded', open ? 'true' : 'false');
                if (open && !detailsLoaded) {
                    detailsLoaded = true;
                    await fillDetails(detailsPanel, machine);
                }
            });

            row.appendChild(detailsButton);
            row.appendChild(detailsPanel);
            return row;
        }

        function specificationLine(specification, machine) {
            const cpu = specification.Cpu;
            const parts = [];

            parts.push(cpu && cpu.Model ? cpu.Model : '-');
            parts.push(cpu && Number.isFinite(cpu.PhysicalCores) && Number.isFinite(cpu.LogicalProcessors)
                ? `${cpu.PhysicalCores}C/${cpu.LogicalProcessors}T`
                : '-');
            parts.push(formatMemory(specification.MemoryMiB));

            const gpus = specification.Gpus || [];
            parts.push(gpus.length > 0
                ? gpus.map(function (gpu) {
                    return `${gpu.Name || '-'}${Number.isFinite(gpu.DedicatedMemoryMiB) ? ` ${formatMemory(gpu.DedicatedMemoryMiB)}` : ''}`;
                }).join(', ')
                : 'no GPU');

            parts.push(formatDisk(specification.FreeDiskGiB));

            if (specification.HasBattery) {
                // Amber "on battery" while it runs on battery (D108).
                parts.push(machine.OnBattery ? '\ud83d\udd0b on battery' : '\ud83d\udd0b');
            }

            return parts.join(' \u00b7 ');
        }

        function loadBar(overview, machine) {
            const wrap = document.createElement('div');
            wrap.className = 'digi-node-load';

            const label = document.createElement('span');
            label.className = 'digi-node-load-label';
            label.textContent = 'Load';

            // The bar is a meter with the same text as its tooltip and its number, so nobody has to
            // depend on the colour (10 §2.1). A red bar is not an error.
            const bar = document.createElement('div');
            bar.className = 'digi-load-bar';
            bar.setAttribute('role', 'meter');
            bar.setAttribute('aria-valuemin', '0');
            bar.setAttribute('aria-valuemax', '100');

            const fill = document.createElement('div');
            fill.className = 'digi-load-fill';
            bar.appendChild(fill);

            const number = document.createElement('span');
            number.className = 'digi-node-load-number';

            const percent = machine.CpuPercent;
            if (Number.isFinite(percent)) {
                const meaning = `Processor ${percent} % busy, all programs together`;
                bar.setAttribute('aria-valuenow', String(percent));
                bar.setAttribute('aria-label', meaning);
                bar.title = meaning;
                fill.style.width = `${percent}%`;

                // The level is the server's (its NodeLoadLevel); the thresholds of D108 (green below
                // 60 %, amber from 60 %, red from 85 %) are only the fallback for a server that sent
                // no level with the number.
                let level = { 1: 'low', 2: 'elevated', 3: 'high' }[overview.LoadLevel];
                if (!level) {
                    level = percent < 60 ? 'low' : (percent < 85 ? 'elevated' : 'high');
                }

                fill.setAttribute('data-level', level);
                number.textContent = `${percent} %`;
            } else {
                // Without a current value (a machine that is off) the bar stays empty and shows "-".
                const meaning = 'Processor load unknown';
                bar.setAttribute('aria-label', meaning);
                bar.title = meaning;
                number.textContent = '\u2014';
            }

            wrap.appendChild(label);
            wrap.appendChild(bar);
            wrap.appendChild(number);
            return wrap;
        }

        async function fillDetails(detailsPanel, machine) {
            const specification = machine.Specification || {};
            const benchmark = specification.Benchmark;
            const budget = machine.Budget;

            detailsPanel.textContent = '';

            function detail(label, text) {
                const line = document.createElement('div');
                line.className = 'digi-node-detail';
                const labelElement = document.createElement('span');
                labelElement.className = 'digi-node-detail-label';
                labelElement.textContent = label;
                const valueElement = document.createElement('span');
                valueElement.textContent = text;
                line.appendChild(labelElement);
                line.appendChild(valueElement);
                detailsPanel.appendChild(line);
            }

            const cpu = specification.Cpu;
            detail('Processor', cpu
                ? `${cpu.Model || '-'}${Number.isFinite(cpu.BaseClockMHz) ? `, ${(cpu.BaseClockMHz / 1000).toFixed(1)} GHz` : ''}${Number.isFinite(cpu.PhysicalCores) ? ` \u00b7 ${cpu.PhysicalCores} cores / ${cpu.LogicalProcessors} threads` : ''}`
                : '-');
            detail('Memory', formatMemory(specification.MemoryMiB));
            detail('Graphics', (specification.Gpus || []).map(function (gpu) {
                return `${gpu.Name || '-'}${Number.isFinite(gpu.DedicatedMemoryMiB) ? ` ${formatMemory(gpu.DedicatedMemoryMiB)}` : ''}`;
            }).join(', ') || '-');
            detail('Disk', formatDisk(specification.FreeDiskGiB));
            detail('Speed', benchmark
                ? `${(benchmark.MultiThread || 0).toLocaleString()} multi-thread \u00b7 ${(benchmark.SingleThread || 0).toLocaleString()} single-thread (measured ${formatAge(benchmark.MeasuredAt)})`
                : '-');
            detail('Connection', Number.isFinite(machine.DownKbps) || Number.isFinite(machine.RttMs)
                ? `${Number.isFinite(machine.DownKbps) ? `${machine.DownKbps} Mbit/s down` : '-'} \u00b7 ${Number.isFinite(machine.RttMs) ? `${machine.RttMs} ms` : '-'}`
                : '-');
            detail('DiGi Node', [
                Number.isFinite(machine.MaxCpuPercent) ? `Max CPU ${machine.MaxCpuPercent} %` : null,
                budget && Number.isFinite(budget.MaxConcurrentJobs) ? `Max ${budget.MaxConcurrentJobs} concurrent jobs` : null,
                `Sandbox ${machine.SandboxOk === true ? 'OK' : (machine.SandboxOk === false ? 'check failed' : 'unknown')}`
            ].filter(Boolean).join(' \u00b7 '));

            const canRunTitle = document.createElement('div');
            canRunTitle.className = 'digi-node-detail-label';
            canRunTitle.textContent = 'Can run';
            detailsPanel.appendChild(canRunTitle);

            const canRunList = document.createElement('div');
            canRunList.className = 'digi-node-canrun';
            canRunList.textContent = 'Loading.';
            detailsPanel.appendChild(canRunList);

            // The verdicts are the server's: a mark per script with the server's own reason
            // ("below recommended: 32 GB memory"), never recomputed in the browser (D63).
            const result = await fetchNodeJson(`${baseUrl()}/user/nodes/fit?nodeId=${encodeURIComponent(machine.Id)}`);
            canRunList.textContent = '';

            if (!result.ok || !result.data) {
                canRunList.textContent = 'The verdicts could not be loaded.';
                return;
            }

            const fits = result.data.NodePackageFits || [];
            if (fits.length === 0) {
                canRunList.textContent = 'No script to run yet.';
                return;
            }

            for (const fit of fits) {
                const verdict = fit.Fit || {};
                const mark = nodeFitMarks[verdict.NodeFit] || { mark: '?', meaning: 'Unknown' };
                const reasons = (verdict.NodeFitItems || []).map(function (item) { return item.Message; }).filter(Boolean);

                const line = document.createElement('div');
                line.className = 'digi-node-canrun-row';
                line.title = reasons.length > 0 ? reasons.join('; ') : mark.meaning;

                const markElement = document.createElement('span');
                markElement.className = 'digi-node-canrun-mark';
                markElement.setAttribute('data-fit', String(verdict.NodeFit));
                markElement.textContent = mark.mark;

                const text = document.createElement('span');
                text.textContent = `${fit.Name || 'Script'}${fit.Version ? ` ${fit.Version}` : ''}${reasons.length > 0 ? ` \u2014 ${reasons.join('; ')}` : ''}`;

                line.appendChild(markElement);
                line.appendChild(text);
                canRunList.appendChild(line);
            }
        }

        function signInAgain() {
            window.location.assign(`${baseUrl()}/login?returnUrl=${encodeURIComponent(window.location.pathname + window.location.search)}`);
        }

        load();
        createNodePoll(section, 10 * 1000, load).start();
    }

    /**
     * Wires the pairing page - /settings/nodes/pair?code=, opened by the tray: looks the code up,
     * shows the requesting machine ("Is this your machine?"), and approves it on Connect.
     *
     * The code leaves the address bar and the browser history at once (history.replaceState): it is
     * single-use and lives 10 minutes, but it is still a secret the page must not keep. The server
     * answers this page with Referrer-Policy: no-referer and Cache-Control: no-store
     * (UserController.SettingsNodesPair), and this script loads nothing from any other host.
     *
     * Expected hooks: [data-role="pairing-machine"], [data-role="pairing-error"],
     * [data-role="pairing-name"] (optional display name), [data-role="pairing-replace"] (optional
     * select of the account's machines to replace, D118), [data-role="pairing-connect"] and
     * [data-role="pairing-cancel"]. Without a code in the address, [data-role="pairing-code"] is
     * wired as the code field instead.
     */
    function setupNodePairing() {
        const machineElement = document.querySelector('[data-role="pairing-machine"]');
        const errorElement = document.querySelector('[data-role="pairing-error"]');
        const nameInput = document.querySelector('[data-role="pairing-name"]');
        const replaceSelect = document.querySelector('[data-role="pairing-replace"]');
        const connectButton = document.querySelector('[data-role="pairing-connect"]');
        const cancelButton = document.querySelector('[data-role="pairing-cancel"]');
        const codeInput = document.querySelector('[data-role="pairing-code"]');

        function showError(text) {
            if (errorElement) {
                errorElement.textContent = text;
                errorElement.hidden = !text;
            }
        }

        let code = new URLSearchParams(window.location.search).get('code') || '';

        // The code is out of the address bar and out of the history at once - reloading cannot
        // repeat the lookup and Back does not bring the address back.
        if (code) {
            history.replaceState(null, '', window.location.pathname + window.location.hash);
        }

        async function lookup(value) {
            showError('');

            const result = await fetchNodeJson(`${baseUrl()}/user/nodes/pairing?code=${encodeURIComponent(value)}`);
            if (!result.ok || !result.data) {
                if (machineElement) {
                    machineElement.textContent = '';
                }

                showError(result.status === 404
                    ? 'There is no such pairing. It may have been used or expired - open DiGi Node on the machine again.'
                    : 'The pairing could not be loaded. Try again later.');
                return;
            }

            if (machineElement) {
                // The server sends the text to show: machine name, operating system, country.
                machineElement.textContent = `${result.data.MachineName || 'Machine'} \u00b7 ${result.data.OsVersion || '-'} \u00b7 ${result.data.Country || '-'}`;
            }
        }

        async function approve() {
            showError('');

            if (connectButton) {
                connectButton.disabled = true;
            }

            // The wire names of the upstream's NodePairingApproveRequest: UserCode, Name, ReplaceNodeId.
            const body = { UserCode: code };
            if (nameInput && nameInput.value.trim()) {
                body.Name = nameInput.value.trim();
            }

            if (replaceSelect && replaceSelect.value) {
                body.ReplaceNodeId = replaceSelect.value;
            }

            const result = await postNodeJson(`${baseUrl()}/user/nodes/pairing/approve`, body);

            if (connectButton) {
                connectButton.disabled = false;
            }

            if (result.ok) {
                if (machineElement) {
                    machineElement.textContent = 'Connected.';
                }

                return;
            }

            showError(result.status === 403 ? 'Sign in with your password to connect a machine.'
                : result.status === 404 ? 'There is no such pairing. It may have been used or expired.'
                    : result.status === 409 ? 'There is no room for another machine on this account.'
                        : result.status === 429 ? 'Too many attempts. Try again later.'
                            : 'The machine could not be connected. Try again later.');
        }

        if (connectButton) {
            connectButton.addEventListener('click', function (event) {
                event.preventDefault();
                approve();
            });
        }

        if (cancelButton) {
            cancelButton.addEventListener('click', function (event) {
                event.preventDefault();
                window.location.assign(`${baseUrl()}/settings/nodes`);
            });
        }

        if (code) {
            // The replace picker is optional (D118): filled from the machine list when the view has one.
            if (replaceSelect) {
                fetchNodeJson(`${baseUrl()}/user/nodes`).then(function (result) {
                    const overviews = (result.data && result.data.NodeOverviews) || [];
                    for (const overview of overviews) {
                        const machine = overview.Node || {};
                        const option = document.createElement('option');
                        option.value = machine.Id || '';
                        option.textContent = (machine.DisplayName || machine.MachineName || 'Machine');
                        replaceSelect.appendChild(option);
                    }
                });
            }

            lookup(code);
            return;
        }

        if (codeInput) {
            codeInput.addEventListener('change', function () {
                code = (codeInput.value || '').trim();
                if (code) {
                    lookup(code);
                }
            });
        } else {
            showError('This link has no pairing code.');
        }
    }

    /**
     * Wires the Jobs section of the Nodes tab: the job list with its progress and its Cancel and
     * Run again buttons, and the machine picker of the run form with the fit marks of the chosen
     * script - fits, below recommended (with the reason, still selectable) or below a minimum
     * (greyed out) - straight from the server's fit route.
     *
     * Expected hooks inside sectionId: [data-role="list"], [data-role="empty"], [data-role="status"],
     * and for the run form: [data-role="run-script"] (select), [data-role="run-machine"] (select),
     * [data-role="run-input"] (textarea with the input JSON), [data-role="run-submit"] (button).
     * Polls as 10 §2.3 asks: every 3 s while a job starts, runs or stops, every 10 s while jobs
     * only wait, every 30 s otherwise.
     *
     * @param {string} sectionId - The id of the element holding the jobs section.
     */
    function setupNodeJobs(sectionId) {
        const section = document.getElementById(sectionId);
        if (!section) {
            return;
        }

        const listElement = section.querySelector('[data-role="list"]');
        const emptyElement = section.querySelector('[data-role="empty"]');
        const scriptSelect = section.querySelector('[data-role="run-script"]');
        const machineSelect = section.querySelector('[data-role="run-machine"]');
        const inputArea = section.querySelector('[data-role="run-input"]');
        const runButton = section.querySelector('[data-role="run-submit"]');

        let machineNames = {};

        async function load() {
            const result = await fetchNodeJson(`${baseUrl()}/user/nodes/jobs?take=20`);
            if (!result.ok) {
                return null;
            }

            const jobs = (result.data && result.data.NodeJobs) || [];

            if (Object.keys(machineNames).length === 0) {
                const machines = await fetchNodeJson(`${baseUrl()}/user/nodes`);
                const overviews = (machines.data && machines.data.NodeOverviews) || [];
                for (const overview of overviews) {
                    const machine = overview.Node || {};
                    machineNames[machine.Id] = machine.DisplayName || machine.MachineName || 'Machine';
                }
            }

            if (listElement) {
                listElement.textContent = '';
                for (const job of jobs) {
                    listElement.appendChild(jobRow(job));
                }
            }

            if (emptyElement) {
                emptyElement.hidden = jobs.length > 0;
            }

            // 10 §2.3: 3 s while a job starts, runs or stops (also a fresh Queued), 10 s while jobs
            // only wait, 30 s otherwise.
            const active = jobs.some(function (job) {
                return job.Status === 2 || job.Status === 3 || job.Status === 4
                    || (job.Status === 1 && Date.now() - Date.parse(job.CreatedAt || '') < 60 * 1000);
            });
            const waiting = jobs.some(function (job) {
                return job.Status === 1 || job.Status === 5 || job.Status === 6;
            });

            return active ? 3 * 1000 : (waiting ? 10 * 1000 : 30 * 1000);
        }

        function jobRow(job) {
            const row = document.createElement('div');
            row.className = 'digi-node-job';
            row.setAttribute('data-job-id', job.Id || '');

            const title = document.createElement('div');
            title.className = 'digi-node-job-head';
            title.textContent = `${job.PackageName || 'Job'} \u00b7 ${machineNames[job.ClaimedNodeId] || machineNames[job.NodeId] || 'Any machine'} \u00b7 ${nodeJobStatusTexts[job.Status] || 'Unknown'}`;
            row.appendChild(title);

            const total = job.ProgressTotal;
            const current = job.ProgressCurrent;
            if (Number.isFinite(total) && total > 0 && Number.isFinite(current)) {
                const progress = document.createElement('div');
                progress.className = 'digi-node-job-progress';

                const bar = document.createElement('div');
                bar.className = 'digi-load-bar';
                bar.setAttribute('role', 'meter');
                bar.setAttribute('aria-valuemin', '0');
                bar.setAttribute('aria-valuemax', String(total));
                bar.setAttribute('aria-valuenow', String(current));
                const percent = Math.round((current / total) * 100);
                const meaning = `${current.toLocaleString()} of ${total.toLocaleString()} (${percent} %)`;
                bar.setAttribute('aria-label', meaning);
                bar.title = meaning;

                const fill = document.createElement('div');
                fill.className = 'digi-load-fill';
                fill.setAttribute('data-level', 'low');
                fill.style.width = `${percent}%`;
                bar.appendChild(fill);

                const numbers = document.createElement('span');
                numbers.className = 'digi-node-load-number';
                numbers.textContent = `${current.toLocaleString()}/${total.toLocaleString()}`;

                progress.appendChild(bar);
                progress.appendChild(numbers);
                row.appendChild(progress);
            }

            if (job.ProgressMessage) {
                const message = document.createElement('div');
                message.className = 'digi-node-job-message';
                message.textContent = job.ProgressMessage;
                row.appendChild(message);
            }

            if (job.Status === 1 || job.Status === 2 || job.Status === 3 || job.Status === 4) {
                row.appendChild(jobButton('Cancel', async function () {
                    // The wire name of UserNodeJobCancelParameter.
                    await postNodeJson(`${baseUrl()}/user/nodes/jobs/cancel`, { Id: job.Id });
                    await load();
                }));
            }

            if (job.Status === 11 || job.Status === 12 || job.Status === 13) {
                row.appendChild(jobButton('Run again', async function () {
                    // The wire name of UserNodeJobRerunParameter; no PackageId means the same script.
                    await postNodeJson(`${baseUrl()}/user/nodes/jobs/rerun`, { Id: job.Id });
                    await load();
                }));
            }

            return row;
        }

        function jobButton(text, action) {
            const button = document.createElement('button');
            button.type = 'button';
            button.className = 'gis-button';
            button.textContent = text;
            button.addEventListener('click', async function () {
                button.disabled = true;
                await action();
                button.disabled = false;
            });
            return button;
        }

        if (scriptSelect) {
            fetchNodeJson(`${baseUrl()}/user/nodes/packages`).then(function (result) {
                const packages = (result.data && result.data.NodePackages) || [];
                for (const nodePackage of packages) {
                    const manifest = nodePackage.Manifest || {};
                    const option = document.createElement('option');
                    option.value = nodePackage.Id || '';
                    option.textContent = `${manifest.Name || 'Script'}${manifest.Version ? ` ${manifest.Version}` : ''}`;
                    scriptSelect.appendChild(option);
                }

                fillMachinePicker();
            });

            scriptSelect.addEventListener('change', fillMachinePicker);
        }

        async function fillMachinePicker() {
            if (!machineSelect) {
                return;
            }

            machineSelect.textContent = '';

            function option(text, value, disabled, title) {
                const element = document.createElement('option');
                element.value = value;
                element.textContent = text;
                element.disabled = !!disabled;
                if (title) {
                    element.title = title;
                }

                machineSelect.appendChild(element);
            }

            option('Any of my machines', 'OwnNodes', false, '');
            option('Any machine I can use', 'AnyAccessibleNode', false, '');

            const packageId = scriptSelect ? scriptSelect.value : '';
            if (!packageId) {
                return;
            }

            // The marks and their reasons are the server's verdicts (NodeFit), never computed here.
            const result = await fetchNodeJson(`${baseUrl()}/user/nodes/packages/fit?packageId=${encodeURIComponent(packageId)}`);
            const fits = (result.data && result.data.NodeMachineFits) || [];

            for (const fit of fits) {
                const verdict = fit.Fit || {};
                const mark = nodeFitMarks[verdict.NodeFit] || { mark: '?', meaning: 'Unknown' };
                const reasons = (verdict.NodeFitItems || []).map(function (item) { return item.Message; }).filter(Boolean);
                const reason = reasons.length > 0 ? reasons.join('; ') : mark.meaning;

                option(`${mark.mark} ${fit.Name || 'Machine'}`, fit.NodeId || '', verdict.NodeFit === 3, reason);
            }
        }

        if (runButton) {
            runButton.addEventListener('click', async function () {
                const packageId = scriptSelect ? scriptSelect.value : '';
                const machineValue = machineSelect ? machineSelect.value : 'OwnNodes';
                if (!packageId) {
                    return;
                }

                runButton.disabled = true;

                // The wire names of the upstream's NodeJobCreateRequest: PackageId, Target, NodeId,
                // InputJson (JSON as text), RequestId. Target is the number of the NodeJobTarget.
                const body = {
                    PackageId: packageId,
                    Target: machineValue === 'AnyAccessibleNode' ? 3 : (machineValue === 'OwnNodes' ? 2 : 1),
                    InputJson: (inputArea && inputArea.value.trim()) || '{}',
                    RequestId: newNodeRequestId()
                };

                if (body.Target === 1) {
                    body.NodeId = machineValue;
                }

                const result = await postNodeJson(`${baseUrl()}/user/nodes/jobs`, body);
                runButton.disabled = false;

                if (result.ok) {
                    await load();
                }
            });
        }

        load();
        createNodePoll(section, 10 * 1000, load).start();
    }

    /**
     * Wires the Activity section of the Nodes tab: every event the server still keeps (90 days by
     * default), newest first, filterable by machine, job and category - the filtering is the
     * server's - each with who did it and what can be done about it. Also the notification
     * preferences of the section, written as a whole.
     *
     * Expected hooks inside sectionId: [data-role="list"], [data-role="empty"], [data-role="status"],
     * [data-role="filter-node"] (select), [data-role="filter-job"] (input), [data-role="filter-category"]
     * (select) and [data-role="notifications"] (the preferences block).
     *
     * @param {string} sectionId - The id of the element holding the activity section.
     */
    function setupNodeActivity(sectionId) {
        const section = document.getElementById(sectionId);
        if (!section) {
            return;
        }

        const listElement = section.querySelector('[data-role="list"]');
        const emptyElement = section.querySelector('[data-role="empty"]');
        const nodeFilter = section.querySelector('[data-role="filter-node"]');
        const jobFilter = section.querySelector('[data-role="filter-job"]');
        const categoryFilter = section.querySelector('[data-role="filter-category"]');
        const notificationsElement = section.querySelector('[data-role="notifications"]');

        if (categoryFilter && categoryFilter.options.length === 0) {
            categoryFilter.appendChild(new Option('Every category', ''));
            for (const key of Object.keys(nodeCategoryTexts)) {
                categoryFilter.appendChild(new Option(nodeCategoryTexts[key], nodeCategoryTexts[key].split(' ')[0].toLowerCase()));
            }
        }

        if (nodeFilter) {
            fetchNodeJson(`${baseUrl()}/user/nodes`).then(function (result) {
                nodeFilter.appendChild(new Option('Every machine', ''));
                const overviews = (result.data && result.data.NodeOverviews) || [];
                for (const overview of overviews) {
                    const machine = overview.Node || {};
                    nodeFilter.appendChild(new Option(machine.DisplayName || machine.MachineName || 'Machine', machine.Id || ''));
                }
            });

            nodeFilter.addEventListener('change', load);
        }

        if (jobFilter) {
            jobFilter.addEventListener('change', load);
        }

        if (categoryFilter) {
            categoryFilter.addEventListener('change', load);
        }

        async function load() {
            const parameters = ['take=50'];
            if (nodeFilter && nodeFilter.value) {
                parameters.push(`nodeId=${encodeURIComponent(nodeFilter.value)}`);
            }

            if (jobFilter && jobFilter.value.trim()) {
                parameters.push(`jobId=${encodeURIComponent(jobFilter.value.trim())}`);
            }

            if (categoryFilter && categoryFilter.value) {
                parameters.push(`category=${encodeURIComponent(categoryFilter.value)}`);
            }

            const result = await fetchNodeJson(`${baseUrl()}/user/nodes/events?${parameters.join('&')}`);
            if (!result.ok) {
                return null;
            }

            const events = (result.data && result.data.NodeEvents) || [];
            if (listElement) {
                listElement.textContent = '';
                for (const event of events) {
                    listElement.appendChild(eventRow(event));
                }
            }

            if (emptyElement) {
                emptyElement.hidden = events.length > 0;
            }

            return 30 * 1000;
        }

        function eventRow(event) {
            const row = document.createElement('div');
            row.className = 'digi-node-event';

            const head = document.createElement('div');
            head.className = 'digi-node-event-head';

            const time = document.createElement('span');
            time.className = 'digi-node-event-time';
            time.textContent = formatAge(event.CreatedAt);

            const who = document.createElement('span');
            who.className = 'digi-node-event-actor';
            who.textContent = nodeActorTexts[event.Actor] || 'Unknown';

            const category = document.createElement('span');
            category.className = 'digi-node-event-category';
            category.textContent = nodeCategoryTexts[event.Category] || '';

            head.appendChild(time);
            head.appendChild(who);
            head.appendChild(category);
            row.appendChild(head);

            const text = document.createElement('div');
            // The text is the server's own (17 §4): what happened, in the words the service chose.
            text.className = 'digi-node-event-text';
            text.textContent = event.Text || '';
            row.appendChild(text);

            const actions = document.createElement('div');
            actions.className = 'digi-node-event-actions';

            if (event.JobId) {
                const openButton = eventButton('Open job', function () {
                    if (jobFilter) {
                        jobFilter.value = event.JobId;
                    }

                    return load();
                });
                actions.appendChild(openButton);

                if (event.Type === 3 || event.Type === 4) {
                    actions.appendChild(eventButton('Run again', async function () {
                        await postNodeJson(`${baseUrl()}/user/nodes/jobs/rerun`, { Id: event.JobId });
                        return load();
                    }));
                }
            }

            if (!event.ReadAt) {
                actions.appendChild(eventButton('Mark read', async function () {
                    // The wire name of the upstream's NodeEventReadRequest.
                    await postNodeJson(`${baseUrl()}/user/nodes/events/read`, { Ids: [event.Id] });
                    return load();
                }));
            }

            if (actions.childNodes.length > 0) {
                row.appendChild(actions);
            }

            return row;
        }

        function eventButton(text, action) {
            const button = document.createElement('button');
            button.type = 'button';
            button.className = 'gis-button';
            button.textContent = text;
            button.addEventListener('click', async function () {
                button.disabled = true;
                await action();
                button.disabled = false;
            });
            return button;
        }

        if (notificationsElement) {
            fillNotifications(notificationsElement);
        }

        async function fillNotifications(element) {
            const result = await fetchNodeJson(`${baseUrl()}/user/nodes/notifications`);
            element.textContent = '';

            if (!result.ok || !result.data) {
                element.textContent = 'The notification preferences could not be loaded.';
                return;
            }

            const preferences = result.data.NodeNotificationPreferences || [];
            const saved = [];

            for (const preference of preferences) {
                const line = document.createElement('div');
                line.className = 'digi-node-notification';

                const label = document.createElement('span');
                label.textContent = nodeCategoryTexts[preference.Category] || 'Unknown';
                line.appendChild(label);

                for (const channel of [1, 2, 3]) {
                    const checkbox = document.createElement('input');
                    checkbox.type = 'checkbox';
                    checkbox.checked = (preference.Channels || []).indexOf(channel) !== -1;
                    // Security cannot be muted - the server refuses it - so the box is fixed on.
                    checkbox.disabled = preference.Category === 1;

                    const channelLabel = document.createElement('label');
                    channelLabel.appendChild(checkbox);
                    channelLabel.appendChild(document.createTextNode(['Bell', 'Tray', 'E-mail'][channel - 1]));
                    line.appendChild(channelLabel);
                }

                saved.push({ preference: preference, line: line });
                element.appendChild(line);
            }

            const saveButton = document.createElement('button');
            saveButton.type = 'button';
            saveButton.className = 'gis-button';
            saveButton.textContent = 'Save preferences';
            saveButton.addEventListener('click', async function () {
                saveButton.disabled = true;

                const body = {
                    NodeNotificationPreferences: saved.map(function (entry) {
                        const channels = [];
                        const checkboxes = entry.line.querySelectorAll('input[type="checkbox"]');
                        checkboxes.forEach(function (checkbox, index) {
                            if (checkbox.checked) {
                                channels.push(index + 1);
                            }
                        });

                        return { Category: entry.preference.Category, Channels: channels };
                    })
                };

                await postNodeJson(`${baseUrl()}/user/nodes/notifications`, body);
                saveButton.disabled = false;
            });
            element.appendChild(saveButton);
        }

        load();
        createNodePoll(section, 30 * 1000, load).start();
    }

    /**
     * Wires the bell of the site header: the count of unread warnings, decisions and security
     * events, polled every 60 seconds and only while the visitor is signed in and the page is
     * visible (10 §2.5).
     *
     * The server says whether the bell is wanted at all: on poll: false (an account without a
     * machine, a shared machine, an active job, an invitation and such) the page asks once per page
     * load and shows no bell. Expected hooks: elementId holds [data-role="bell-count"] (created when
     * the partial has none) and, optionally, [data-role="bell-list"] for the short list the bell
     * opens with.
     *
     * @param {string} elementId - The id of the bell element in the header.
     */
    function setupNodeBell(elementId) {
        const element = document.getElementById(elementId);
        if (!element) {
            return;
        }

        const listElement = document.querySelector('[data-role="bell-list"]');
        let countElement = element.querySelector('[data-role="bell-count"]');
        if (!countElement) {
            countElement = document.createElement('span');
            countElement.setAttribute('data-role', 'bell-count');
            element.appendChild(countElement);
        }

        let timer = null;

        async function tick() {
            if (!isLoggedIn()) {
                element.hidden = true;
                return;
            }

            const result = await fetchNodeJson(`${baseUrl()}/user/nodes/events/summary`);
            if (!result.ok || !result.data) {
                schedule();
                return;
            }

            if (!result.data.Poll) {
                // The server's decision (D62): this page asked once and shows no bell.
                element.hidden = true;
                window.clearTimeout(timer);
                return;
            }

            element.hidden = false;
            const unread = result.data.Unread || 0;
            countElement.textContent = unread > 0 ? String(unread) : '';
            countElement.setAttribute('data-pinned', result.data.Pinned ? 'true' : 'false');

            schedule();
        }

        function schedule() {
            window.clearTimeout(timer);
            if (document.visibilityState === 'visible') {
                timer = window.setTimeout(tick, 60 * 1000);
            }
        }

        document.addEventListener('visibilitychange', function () {
            if (document.visibilityState === 'visible' && !element.hidden) {
                tick();
            } else {
                window.clearTimeout(timer);
            }
        });

        element.addEventListener('click', async function () {
            if (!listElement) {
                return;
            }

            const result = await fetchNodeJson(`${baseUrl()}/user/nodes/events?take=5`);
            listElement.textContent = '';

            const events = (result.data && result.data.NodeEvents) || [];
            for (const event of events) {
                const line = document.createElement('div');
                line.className = 'digi-bell-event';
                line.textContent = `${formatAge(event.CreatedAt)} \u2014 ${event.Text || ''}`;
                listElement.appendChild(line);
            }
        });

        tick();
    }

    /**
     * Wires the "Limits and storage" card of the Nodes tab: what the account uses of its limits and
     * how long its jobs and files are kept, from the settings relay (24 §3). Each setting can be
     * changed or reset to the default; the server owns the ranges and refuses a value outside them.
     *
     * Expected hooks inside sectionId: [data-role="list"], [data-role="empty"] and [data-role="status"].
     *
     * @param {string} sectionId - The id of the element holding the settings card.
     */
    function setupNodeSettings(sectionId) {
        const section = document.getElementById(sectionId);
        if (!section) {
            return;
        }

        const listElement = section.querySelector('[data-role="list"]');
        const emptyElement = section.querySelector('[data-role="empty"]');
        const statusElement = section.querySelector('[data-role="status"]');

        function showStatus(text, isError) {
            if (!statusElement) {
                return;
            }

            statusElement.textContent = text;
            statusElement.classList.toggle('text-danger', !!isError);
            statusElement.hidden = !text;
        }

        async function load() {
            const result = await fetchNodeJson(`${baseUrl()}/user/nodes/settings`);
            if (!result.ok) {
                showStatus('The settings could not be loaded. Try again later.', true);
                return null;
            }

            const settings = (result.data && result.data.NodeSettingResults) || [];
            const usages = (result.data && result.data.NodeSettingUsages) || [];

            if (listElement) {
                listElement.textContent = '';
                for (const setting of settings) {
                    listElement.appendChild(settingRow(setting, usages));
                }
            }

            if (emptyElement) {
                emptyElement.hidden = settings.length > 0;
            }

            return null;
        }

        function settingRow(setting, usages) {
            const row = document.createElement('div');
            row.className = 'digi-node-setting';

            const label = document.createElement('span');
            label.className = 'digi-node-setting-key';
            label.textContent = setting.Key || '';
            row.appendChild(label);

            const input = document.createElement('input');
            input.type = 'number';
            input.value = Number.isFinite(setting.Value) ? String(setting.Value) : '';
            row.appendChild(input);

            const range = document.createElement('span');
            range.className = 'digi-node-setting-range';
            range.textContent = Number.isFinite(setting.Minimum) && Number.isFinite(setting.Maximum)
                ? `${setting.Minimum} \u2026 ${setting.Maximum}`
                : '';
            row.appendChild(range);

            const usage = usages.find(function (item) { return item.Key === setting.Key; });
            if (usage && Number.isFinite(usage.Value)) {
                const usageElement = document.createElement('span');
                usageElement.className = 'digi-node-setting-usage';
                usageElement.textContent = `using ${usage.Value}`;
                row.appendChild(usageElement);
            }

            const saveButton = document.createElement('button');
            saveButton.type = 'button';
            saveButton.className = 'gis-button';
            saveButton.textContent = 'Save';
            saveButton.addEventListener('click', async function () {
                saveButton.disabled = true;
                // The wire names of the upstream's NodeUserSettingRequest: Key, Value.
                const result = await postNodeJson(`${baseUrl()}/user/nodes/settings`, {
                    Key: setting.Key,
                    Value: input.value === '' ? null : Number(input.value)
                });
                saveButton.disabled = false;
                showStatus(result.ok ? 'Saved.' : refusalText(result.status), !result.ok);
                if (result.ok) {
                    await load();
                }
            });
            row.appendChild(saveButton);

            const resetButton = document.createElement('button');
            resetButton.type = 'button';
            resetButton.className = 'gis-button';
            resetButton.textContent = 'Reset';
            resetButton.addEventListener('click', async function () {
                resetButton.disabled = true;
                const result = await postNodeJson(`${baseUrl()}/user/nodes/settings`, { Key: setting.Key, Value: null });
                resetButton.disabled = false;
                showStatus(result.ok ? 'Reset to the default.' : refusalText(result.status), !result.ok);
                if (result.ok) {
                    await load();
                }
            });
            row.appendChild(resetButton);

            return row;
        }

        function refusalText(status) {
            return status === 400 ? 'That value is outside the allowed range.'
                : status === 403 ? 'You may not change this setting.'
                    : status === 401 ? 'Sign in again to change settings.'
                        : 'Saving failed. Try again later.';
        }

        load();
    }

    function setup() {
        setupHeader();
        setupKeepAlive();
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', setup);
    } else {
        setup();
    }

    return {
        fetchWithAuth: fetchWithAuth,
        getUser: getUser,
        isLoggedIn: isLoggedIn,
        logout: logout,
        refresh: refresh,
        setupLoginForm: setupLoginForm,
        setupAccessTokens: setupAccessTokens,
        setupSettingsForm: setupSettingsForm,
        setupNodes: setupNodes,
        setupNodePairing: setupNodePairing,
        setupNodeJobs: setupNodeJobs,
        setupNodeActivity: setupNodeActivity,
        setupNodeBell: setupNodeBell,
        setupNodeSettings: setupNodeSettings,
        signIn: signIn
    };
})();
