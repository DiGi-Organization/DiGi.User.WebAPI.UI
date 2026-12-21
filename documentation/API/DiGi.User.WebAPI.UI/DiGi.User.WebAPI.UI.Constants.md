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

<a name='DiGi.User.WebAPI.UI.Constants.Default.ClientAddressHeaderName'></a>

## Default\.ClientAddressHeaderName Field

The request header the relay names the signing\-in browser's address in, for the service's limit on sign\-in attempts\. It must match `Constants.SignIn.ClientAddressHeaderName` of DiGi\.User\.WebAPI, which reads it only from the web servers named in its `DIGI_TRUSTED_RELAYS`\.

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

<a name='DiGi.User.WebAPI.UI.Constants.Default.UserAccessTokensUri'></a>

## Default\.UserAccessTokensUri Field

The address of the authentication service's personal access token routes: GET lists the signed\-in user's active tokens, POST creates one, DELETE \(with `id`\) revokes one\.

```csharp
public const string UserAccessTokensUri = "https://api.digiproject.uk/user/accesstokens";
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