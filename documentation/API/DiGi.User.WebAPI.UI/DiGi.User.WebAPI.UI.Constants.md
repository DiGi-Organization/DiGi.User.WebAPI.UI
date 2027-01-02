#### [DiGi\.User\.WebAPI\.UI](DiGi.User.WebAPI.UI.Overview.md 'DiGi\.User\.WebAPI\.UI\.Overview')

## DiGi\.User\.WebAPI\.UI\.Constants Namespace
### Classes

<a name='DiGi.User.WebAPI.UI.Constants.Default'></a>

## Default Class

Defaults of the sign\-in relay: the session cookie, the user authentication service it relays to, and the HTTP client used for it\.

```csharp
public static class Default
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Default
### Fields

<a name='DiGi.User.WebAPI.UI.Constants.Default.AdministrativeAreal2DReferencesByIdsUri'></a>

## Default\.AdministrativeAreal2DReferencesByIdsUri Field

The areas of the GIS service by their identifiers, without geometry, which names the counties in the parameters of a run\. A POST with the identifiers as a JSON array\.

```csharp
public const string AdministrativeAreal2DReferencesByIdsUri = "https://api.digiproject.uk/gis/administrativeareal2D/administrativeareal2Dreferencesbyids";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.AdministrativeAreal2DReferencesByNameUri'></a>

## Default\.AdministrativeAreal2DReferencesByNameUri Field

The name search of the administrative areas of the GIS service, which the county picker of the run form reads\. It answers every area type whose name holds the text, each county part with its own identifier\. The full list of counties is never read: it carries the geometry, over 200 MB\.

```csharp
public const string AdministrativeAreal2DReferencesByNameUri = "https://api.digiproject.uk/gis/administrativeareal2D/referencesbyname";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.ClientAddressHeaderName'></a>

## Default\.ClientAddressHeaderName Field

The request header the relay names the signing\-in browser's address in, for the service's limit on sign\-in attempts\. It must match `HeaderName` of `DiGi.WebAPI.Constants.ClientAddress`, which the shared rule `DiGi.WebAPI.Query.ClientAddress` reads only when the request arrives from one of the web servers named in `DIGI_TRUSTED_RELAYS` \(`DiGi.WebAPI.Constants.ClientAddress.TrustedRelaysEnvironmentVariable`\) \(DiGi\-Organization/DiGi\.WebAPI\#9\)\.

This is a deliberate copy of that constant: this library takes no reference to DiGi.WebAPI, so the two values must be changed together (`grep` for `X-DiGi-Client-IP` finds every copy).

Not `CF-Connecting-IP`: the service is behind Cloudflare, which refuses a request that already carries that header (403, error 1000) - it broke every sign-in (DiGi-Organization/DiGi.User.WebAPI.UI#18).

```csharp
public const string ClientAddressHeaderName = "X-DiGi-Client-IP";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.HttpClientName'></a>

## Default\.HttpClientName Field

The name of the [System\.Net\.Http\.IHttpClientFactory](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.ihttpclientfactory 'System\.Net\.Http\.IHttpClientFactory') client used for every request to the user authentication service, registered by [InitializeAsync\(this IServiceCollection\)](DiGi.User.WebAPI.UI.md#DiGi.User.WebAPI.UI.Modify.InitializeAsync(thisMicrosoft.Extensions.DependencyInjection.IServiceCollection) 'DiGi\.User\.WebAPI\.UI\.Modify\.InitializeAsync\(this Microsoft\.Extensions\.DependencyInjection\.IServiceCollection\)')\.

```csharp
public const string HttpClientName = "DiGi.User.WebAPI.UI";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.HttpClientTimeoutSeconds'></a>

## Default\.HttpClientTimeoutSeconds Field

The timeout of [HttpClientName](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.Default.HttpClientName 'DiGi\.User\.WebAPI\.UI\.Constants\.Default\.HttpClientName'), in seconds\.

Short on purpose: every page that asks who the visitor is waits for this answer, and an unreachable service must end in "not signed in" (fail closed) within seconds, not after the 100 s default.

```csharp
public const int HttpClientTimeoutSeconds = 10;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.UI.Constants.Default.NodeDownloadUri'></a>

## Default\.NodeDownloadUri Field

The installer the download page sends the browser to\. It is served as a file of the `node/releases` folder with `Content-Disposition: attachment` and `X-Content-Type-Options: nosniff`, so a downloaded artifact never runs as a page of the site\.

```csharp
public const string NodeDownloadUri = "https://api.digiproject.uk/node/releases/DiGi.Node-win-Setup.exe";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.NodeReleasesUri'></a>

## Default\.NodeReleasesUri Field

The address of the DiGi Node service's releases: GET `current` describes the current installer \(version, date, size, SHA\-256 of `Setup.exe`\), anonymously\.

```csharp
public const string NodeReleasesUri = "https://api.digiproject.uk/node/releases";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.NodeUserAiUri'></a>

## Default\.NodeUserAiUri Field

The address of the DiGi Node service's AI permission routes of the signed\-in user: GET and POST `permissions`, POST `pause` \(19 §7\)\.

```csharp
public const string NodeUserAiUri = "https://api.digiproject.uk/node/user/ai";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.NodeUserArtifactsUri'></a>

## Default\.NodeUserArtifactsUri Field

The address of the DiGi Node service's artifact routes of the signed\-in user: GET `{sha256}` downloads one, POST `{sha256}/pin` keeps or releases it\.

```csharp
public const string NodeUserArtifactsUri = "https://api.digiproject.uk/node/user/artifacts";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.NodeUserEstimatesUri'></a>

## Default\.NodeUserEstimatesUri Field

The address of the DiGi Node service's estimate route of the signed\-in user: POST says what a run would need and creates nothing\.

```csharp
public const string NodeUserEstimatesUri = "https://api.digiproject.uk/node/user/estimates";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.NodeUserEventsUri'></a>

## Default\.NodeUserEventsUri Field

The address of the DiGi Node service's event routes of the signed\-in user: GET lists the events, GET `summary` gives the bell's counts, POST `read` marks events as read\.

```csharp
public const string NodeUserEventsUri = "https://api.digiproject.uk/node/user/events";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.NodeUserJobsUri'></a>

## Default\.NodeUserJobsUri Field

The address of the DiGi Node service's job routes of the signed\-in user: POST runs a script, GET lists the jobs, GET `{id}` reads one, POST `{id}/cancel` cancels one, POST `{id}/rerun` runs an ended one again\.

```csharp
public const string NodeUserJobsUri = "https://api.digiproject.uk/node/user/jobs";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.NodeUserNodesUri'></a>

## Default\.NodeUserNodesUri Field

The address of the DiGi Node service's machine routes: GET lists the signed\-in user's machines, DELETE \(with `id`\) removes one, POST `{id}/default` sets or clears the account's default machine \(D58\), GET `{id}/fit` gives one machine's "Can run" list\.

```csharp
public const string NodeUserNodesUri = "https://api.digiproject.uk/node/user/nodes";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.NodeUserNotificationsUri'></a>

## Default\.NodeUserNotificationsUri Field

URI of the DiGi Node service's notification preferences of the signed\-in user, read and written as a whole\.

```csharp
public const string NodeUserNotificationsUri = "https://api.digiproject.uk/node/user/notifications/preferences";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.NodeUserPackagesUri'></a>

## Default\.NodeUserPackagesUri Field

The address of the DiGi Node service's package routes of the signed\-in user: GET lists the runnable scripts, GET `{id}/fit` gives every machine's verdict for one of them\.

```csharp
public const string NodeUserPackagesUri = "https://api.digiproject.uk/node/user/packages";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.NodeUserPairingsUri'></a>

## Default\.NodeUserPairingsUri Field

The address of the DiGi Node service's pairing routes for the signed\-in user: GET \(with `userCode`\) looks a waiting pairing up, POST `approve` approves one\.

```csharp
public const string NodeUserPairingsUri = "https://api.digiproject.uk/node/user/pairings";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.NodeUserResultsOverviewUri'></a>

## Default\.NodeUserResultsOverviewUri Field

The address of the DiGi Node service's overview of out\-of\-date results of the signed\-in user: GET compares the stored results of one county part with what a run would calculate them from today\.

```csharp
public const string NodeUserResultsOverviewUri = "https://api.digiproject.uk/node/user/results/overview";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.NodeUserSettingsUri'></a>

## Default\.NodeUserSettingsUri Field

URI of the DiGi Node service's settings of the signed\-in user: GET reads the effective values, POST sets one\.

```csharp
public const string NodeUserSettingsUri = "https://api.digiproject.uk/node/user/settings";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.NodeUserSetupsUri'></a>

## Default\.NodeUserSetupsUri Field

The address of the DiGi Node service's saved setups of the signed\-in user: GET lists them, POST saves one, POST `{id}/update` changes one, DELETE `?id=` removes one\.

```csharp
public const string NodeUserSetupsUri = "https://api.digiproject.uk/node/user/setups";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.NodeUserWorkflowsUri'></a>

## Default\.NodeUserWorkflowsUri Field

The address of the DiGi Node service's workflow routes of the signed\-in user: GET `definitions` lists what can be started, POST starts one, GET lists them, GET `{id}` reads one, POST `{id}/cancel` cancels one, POST `{id}/pause` and `{id}/resume` pause one and let it go on\.

```csharp
public const string NodeUserWorkflowsUri = "https://api.digiproject.uk/node/user/workflows";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.NodeWebAPIUri'></a>

## Default\.NodeWebAPIUri Field

Base URI of the DiGi Node service \(DiGi\.Node\.WebAPI\) the node relay routes ask, on the same edge host under the `node` prefix\.

```csharp
public const string NodeWebAPIUri = "https://api.digiproject.uk";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.PlanRefusalCode'></a>

## Default\.PlanRefusalCode Field

The `Code` of a 403 whose body reaches the page: the account's plan does not include a script that was to be run\.

```csharp
public const string PlanRefusalCode = "PackageNotInPlan";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.RunRefusalCode'></a>

## Default\.RunRefusalCode Field

The `Code` of a 400 whose body reaches the page when a run was to be started: a value or a machine was refused\.

```csharp
public const string RunRefusalCode = "InvalidRequest";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.RunSizeRefusalCode'></a>

## Default\.RunSizeRefusalCode Field

The `Code` of a 409 whose body reaches the page when a run was to be started: its values would make too many jobs\.

```csharp
public const string RunSizeRefusalCode = "FanOutLimitExceeded";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.UserAccessTokensUri'></a>

## Default\.UserAccessTokensUri Field

The address of the authentication service's personal access token routes: GET lists the signed\-in user's active tokens, POST creates one, DELETE \(with `id`\) revokes one\.

```csharp
public const string UserAccessTokensUri = "https://api.digiproject.uk/user/accesstokens";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.UserAssistantSettingsUri'></a>

## Default\.UserAssistantSettingsUri Field

The address of the visitor's AI assistant settings and use on the user service\.

```csharp
public const string UserAssistantSettingsUri = "https://api.digiproject.uk/user/assistant/settings";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.UserLoginUri'></a>

## Default\.UserLoginUri Field

URI of the endpoint that exchanges a set of credentials for a session token\.

```csharp
public const string UserLoginUri = "https://api.digiproject.uk/user/login";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.UserLogoutUri'></a>

## Default\.UserLogoutUri Field

URI of the endpoint that terminates the presented session, revoking its token until the token's natural expiration\.

```csharp
public const string UserLogoutUri = "https://api.digiproject.uk/user/logout";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.UserModelsUri'></a>

## Default\.UserModelsUri Field

The address of the visitor's AI models on the user service\.

```csharp
public const string UserModelsUri = "https://api.digiproject.uk/user/models";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.UserPasswordChangeUri'></a>

## Default\.UserPasswordChangeUri Field

URI of the endpoint that changes the password of the authenticated user, ends every other session of the account and answers a new token\.

```csharp
public const string UserPasswordChangeUri = "https://api.digiproject.uk/user/password/change";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.UserRefreshUri'></a>

## Default\.UserRefreshUri Field

URI of the endpoint that issues a new token for the identity carried by the presented one\.

```csharp
public const string UserRefreshUri = "https://api.digiproject.uk/user/session/refresh";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.UserSecureDataUri'></a>

## Default\.UserSecureDataUri Field

URI of the endpoint that reads the stored record of the authenticated user\.

```csharp
public const string UserSecureDataUri = "https://api.digiproject.uk/user/secure-data";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.UserSessionUri'></a>

## Default\.UserSessionUri Field

URI of the endpoint that introspects the presented session\.

```csharp
public const string UserSessionUri = "https://api.digiproject.uk/user/session";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.UserSettingsUri'></a>

## Default\.UserSettingsUri Field

URI of the endpoint that changes the settings \(first and last name\) of the authenticated user and answers its stored record\.

```csharp
public const string UserSettingsUri = "https://api.digiproject.uk/user/settings";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.UserTokenCookieName'></a>

## Default\.UserTokenCookieName Field

The name of the cookie a host keeps a visitor's session token in\.

The token never reaches the browser as a value: the cookie is written HttpOnly by the server and read back by it on every relayed request, so a script on the page cannot read, copy or leak it. See [UserTokenCookieOptions\(\)](DiGi.User.WebAPI.UI.md#DiGi.User.WebAPI.UI.Create.UserTokenCookieOptions() 'DiGi\.User\.WebAPI\.UI\.Create\.UserTokenCookieOptions\(\)').

Every host uses the same name, and that is safe only because the cookie is host-only: gis.digiproject.uk and digi.digiproject.uk each hold their own and never see the other's.

```csharp
public const string UserTokenCookieName = "digi_user_token";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Default.UserWebAPIUri'></a>

## Default\.UserWebAPIUri Field

Base URI of the user authentication service \(DiGi\.User\.WebAPI, hosted by the generic DiGi\.WebAPI\.WindowsService\) the hosts sign their visitors in against\.

```csharp
public const string UserWebAPIUri = "https://api.digiproject.uk";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Session'></a>

## Session Class

Holds constants describing how a host checks and ends a visitor's session\.

```csharp
public static class Session
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Session
### Fields

<a name='DiGi.User.WebAPI.UI.Constants.Session.LogoutTimeoutSeconds'></a>

## Session\.LogoutTimeoutSeconds Field

How long log out waits for the service to revoke the token, in seconds\. The cookie is deleted whatever the service does, so the visitor is not kept waiting for it\.

```csharp
public const int LogoutTimeoutSeconds = 3;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.UI.Constants.Session.RequiredItemKey'></a>

## Session\.RequiredItemKey Field

The key of `HttpContext.Items` set when this request renders a page that needs a session\.

```csharp
public const string RequiredItemKey = "DiGi.User.WebAPI.UI.SessionRequired";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.Session.StateItemKey'></a>

## Session\.StateItemKey Field

The key of `HttpContext.Items` holding the [UserSessionState](DiGi.User.WebAPI.UI.Enums.md#DiGi.User.WebAPI.UI.Enums.UserSessionState 'DiGi\.User\.WebAPI\.UI\.Enums\.UserSessionState') this request found\.

```csharp
public const string StateItemKey = "DiGi.User.WebAPI.UI.UserSessionState";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.SettingsTab'></a>

## SettingsTab Class

The keys of the settings tabs a host lists in [SettingsTabs](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserWebAPIUIOptions.SettingsTabs 'DiGi\.User\.WebAPI\.UI\.Classes\.UserWebAPIUIOptions\.SettingsTabs') \(D50\)\.

```csharp
public static class SettingsTab
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → SettingsTab
### Fields

<a name='DiGi.User.WebAPI.UI.Constants.SettingsTab.Account'></a>

## SettingsTab\.Account Field

The Account tab at `/settings/account`: the profile, and later the password, the sessions and the account deletion\.

```csharp
public const string Account = "Account";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.SettingsTab.Integrations'></a>

## SettingsTab\.Integrations Field

The Integrations tab at `/settings/integrations`: the personal access tokens, and later the AI permissions and the AI models \(D51\)\.

```csharp
public const string Integrations = "Integrations";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.SettingsTab.Nodes'></a>

## SettingsTab\.Nodes Field

The Nodes tab at `/settings/nodes`: the machines, running a calculation, the jobs and the activity \(D51\)\.

```csharp
public const string Nodes = "Nodes";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.SignInReason'></a>

## SignInReason Class

The values of the `reason` query parameter of the sign\-in page: why the visitor is there\. Any other value is ignored\.

They are a wire contract with `wwwroot/js/user.js`.

```csharp
public static class SignInReason
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → SignInReason
### Fields

<a name='DiGi.User.WebAPI.UI.Constants.SignInReason.Ended'></a>

## SignInReason\.Ended Field

The session ended by itself\.

```csharp
public const string Ended = "ended";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.SignInReason.Fresh'></a>

## SignInReason\.Fresh Field

The session is accepted, but an action needs a recent sign\-in with the password\. The page then shows the form also to a signed\-in visitor\.

```csharp
public const string Fresh = "fresh";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.SignInReason.SignedOut'></a>

## SignInReason\.SignedOut Field

The visitor logged out\.

```csharp
public const string SignedOut = "signedout";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Constants.UserModel'></a>

## UserModel Class

The kinds of an AI model connection and the limits this relay applies before it seals a key\. The service applies its own limits to everything it stores\.

```csharp
public static class UserModel
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserModel
### Fields

<a name='DiGi.User.WebAPI.UI.Constants.UserModel.KeyByteCount_Maximum'></a>

## UserModel\.KeyByteCount\_Maximum Field

The longest API key accepted, in UTF\-8 bytes: the service stores 2,048 bytes, 16 of them the tag\.

```csharp
public const int KeyByteCount_Maximum = 2032;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.UI.Constants.UserModel.KeyCharacterCount_Minimum'></a>

## UserModel\.KeyCharacterCount\_Minimum Field

The shortest API key accepted: the last four characters of a shorter one would be most of it\.

```csharp
public const int KeyCharacterCount_Minimum = 9;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.UI.Constants.UserModel.KeyHintCharacterCount'></a>

## UserModel\.KeyHintCharacterCount Field

The number of characters of a key kept in clear, so its owner recognizes it\.

```csharp
public const int KeyHintCharacterCount = 4;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.UI.Constants.UserModel.Kind_Cloud'></a>

## UserModel\.Kind\_Cloud Field

A cloud service called with the visitor's own API key \(`UserModelKind.Cloud` of DiGi\.User\)\.

```csharp
public const int Kind_Cloud = 1;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.UI.Constants.UserModel.Kind_OwnComputer'></a>

## UserModel\.Kind\_OwnComputer Field

A model on the visitor's own computer \(`UserModelKind.OwnComputer` of DiGi\.User\)\.

```csharp
public const int Kind_OwnComputer = 2;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.UI.Constants.UserModel.ProviderCharacterCount_Maximum'></a>

## UserModel\.ProviderCharacterCount\_Maximum Field

The longest service name a key is sealed to; the service stores no longer one\.

```csharp
public const int ProviderCharacterCount_Maximum = 60;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.UI.Constants.UserModel.RequestByteCount_Maximum'></a>

## UserModel\.RequestByteCount\_Maximum Field

The longest request body the model and setting routes accept, in bytes\.

```csharp
public const int RequestByteCount_Maximum = 8192;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')