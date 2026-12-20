#### [DiGi\.User\.WebAPI\.UI](DiGi.User.WebAPI.UI.Overview.md 'DiGi\.User\.WebAPI\.UI\.Overview')

## DiGi\.User\.WebAPI\.UI\.Classes Namespace
### Classes

<a name='DiGi.User.WebAPI.UI.Classes.SettingsNodesModel'></a>

## SettingsNodesModel Class

The model of `Views/User/SettingsNodes.cshtml`: which of its modes the page renders in\.

```csharp
public class SettingsNodesModel
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → SettingsNodesModel
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.SettingsNodesModel.Pairing'></a>

## SettingsNodesModel\.Pairing Property

Gets or sets a value indicating whether the view renders in pairing mode \- the page behind `/settings/nodes/pair?code=`, which the tray's pairing link opens \- rather than as the plain Nodes tab\.

```csharp
public bool Pairing { get; set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.User.WebAPI.UI.Classes.UserAccessTokenParameter'></a>

## UserAccessTokenParameter Class

The body the page posts to create a personal access token, relayed as it stands to the authentication service's `POST user/accesstokens`\.

```csharp
public class UserAccessTokenParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserAccessTokenParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserAccessTokenParameter.Days'></a>

## UserAccessTokenParameter\.Days Property

Gets or sets the lifetime of the token in days; null for the service's default\.

```csharp
public System.Nullable<int> Days { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserAccessTokenParameter.Name'></a>

## UserAccessTokenParameter\.Name Property

Gets or sets the label of the token, such as the name of the tool that will use it\.

```csharp
public string? Name { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserAccessTokenParameter.Scope'></a>

## UserAccessTokenParameter\.Scope Property

Gets or sets the scope the page's scope choice sends \- the scope the token is created for, such as `gis.ortoarea.read` or `node.read`\. Null when the page sends none, and omitted from the relayed body then, so the service gives the token its default scope exactly as it did before the choice existed\.

```csharp
public string? Scope { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserAccessTokenRevokeParameter'></a>

## UserAccessTokenRevokeParameter Class

The body the page posts to revoke one of the signed\-in user's personal access tokens\.

```csharp
public class UserAccessTokenRevokeParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserAccessTokenRevokeParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserAccessTokenRevokeParameter.Id'></a>

## UserAccessTokenRevokeParameter\.Id Property

Gets or sets the identifier of the token to revoke\.

```csharp
public System.Nullable<System.Guid> Id { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserController'></a>

## UserController Class

Controller providing the sign\-in page and the session endpoints a host's pages use, relaying each of them to the user authentication service \(DiGi\.User\.WebAPI\)\.

The session token never reaches the browser. It is written into the host's HttpOnly, host-only cookie by [LoginAsync\(UserLoginParameter, CancellationToken\)](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserController.LoginAsync(DiGi.User.WebAPI.UI.Classes.UserLoginParameter,System.Threading.CancellationToken) 'DiGi\.User\.WebAPI\.UI\.Classes\.UserController\.LoginAsync\(DiGi\.User\.WebAPI\.UI\.Classes\.UserLoginParameter, System\.Threading\.CancellationToken\)'), read back out of that cookie here on every later call, and presented to the service as a bearer token - so a script on the page can act as the visitor but can never read, copy or forward the credential that lets it.

Every POST action accepts `application/json` only, answering 415 otherwise: an HTML form can send only `application/x-www-form-urlencoded`, `multipart/form-data` or `text/plain`, and a script on another origin cannot send JSON without a CORS preflight, which this host never grants. Together with the `SameSite=Lax` cookie ([UserTokenCookieOptions\(\)](DiGi.User.WebAPI.UI.md#DiGi.User.WebAPI.UI.Create.UserTokenCookieOptions() 'DiGi\.User\.WebAPI\.UI\.Create\.UserTokenCookieOptions\(\)')) this is the CSRF defence of these actions; they carry no antiforgery token. Pages post `{}` where an action needs no body.

[Microsoft\.AspNetCore\.Mvc\.ConsumesAttribute](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.consumesattribute 'Microsoft\.AspNetCore\.Mvc\.ConsumesAttribute') alone is not enough: it lets a request with no `Content-Type` through, and a body-less `no-cors` POST from a sibling subdomain is same-site, so it carries the Lax cookie. Every POST action therefore also requires the JSON content type itself.

The host supplies the sign-in view, `Views/User/Login.cshtml`, in its own layout. The settings views (`Views/User/SettingsAccount`, `SettingsIntegrations`, `SettingsNodes`, `SettingsNodesDownload` and the tab bar `_SettingsTabs`) are shipped by this library; a host may override one by placing its own at the same path, and lists the tabs it offers in [SettingsTabs](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserWebAPIUIOptions.SettingsTabs 'DiGi\.User\.WebAPI\.UI\.Classes\.UserWebAPIUIOptions\.SettingsTabs') (D50).

```csharp
public class UserController : Microsoft.AspNetCore.Mvc.Controller
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [Microsoft\.AspNetCore\.Mvc\.Controller](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controller 'Microsoft\.AspNetCore\.Mvc\.Controller') → UserController
### Constructors

<a name='DiGi.User.WebAPI.UI.Classes.UserController.UserController(System.Net.Http.IHttpClientFactory,Microsoft.Extensions.Options.IOptions_DiGi.User.WebAPI.UI.Classes.UserWebAPIUIOptions_)'></a>

## UserController\(IHttpClientFactory, IOptions\<UserWebAPIUIOptions\>\) Constructor

Initializes a new instance of the [UserController](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserController 'DiGi\.User\.WebAPI\.UI\.Classes\.UserController') class\.

```csharp
public UserController(System.Net.Http.IHttpClientFactory httpClientFactory, Microsoft.Extensions.Options.IOptions<DiGi.User.WebAPI.UI.Classes.UserWebAPIUIOptions>? userWebAPIUIOptions=null);
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.UserController(System.Net.Http.IHttpClientFactory,Microsoft.Extensions.Options.IOptions_DiGi.User.WebAPI.UI.Classes.UserWebAPIUIOptions_).httpClientFactory'></a>

`httpClientFactory` [System\.Net\.Http\.IHttpClientFactory](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.ihttpclientfactory 'System\.Net\.Http\.IHttpClientFactory')

The HTTP client factory the [HttpClientName](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.Default.HttpClientName 'DiGi\.User\.WebAPI\.UI\.Constants\.Default\.HttpClientName') client is created from\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.UserController(System.Net.Http.IHttpClientFactory,Microsoft.Extensions.Options.IOptions_DiGi.User.WebAPI.UI.Classes.UserWebAPIUIOptions_).userWebAPIUIOptions'></a>

`userWebAPIUIOptions` [Microsoft\.Extensions\.Options\.IOptions&lt;](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.options.ioptions-1 'Microsoft\.Extensions\.Options\.IOptions\`1')[UserWebAPIUIOptions](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserWebAPIUIOptions 'DiGi\.User\.WebAPI\.UI\.Classes\.UserWebAPIUIOptions')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.options.ioptions-1 'Microsoft\.Extensions\.Options\.IOptions\`1')

The options of the host; this value can be null, in which case the library's default \- all three settings tabs \- applies\.
### Methods

<a name='DiGi.User.WebAPI.UI.Classes.UserController.CreateAccessTokenAsync(DiGi.User.WebAPI.UI.Classes.UserAccessTokenParameter,System.Threading.CancellationToken)'></a>

## UserController\.CreateAccessTokenAsync\(UserAccessTokenParameter, CancellationToken\) Method

Creates a personal access token for the signed\-in visitor and answers its secret, which the service shows this once and never again\.

The service decides what is allowed - the name, the lifetime, the active-token limit - and its 400 or 409 is relayed as it stands. The token is created for the visitor the session cookie names; nothing in the body can choose another.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> CreateAccessTokenAsync(DiGi.User.WebAPI.UI.Classes.UserAccessTokenParameter? userAccessTokenParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.CreateAccessTokenAsync(DiGi.User.WebAPI.UI.Classes.UserAccessTokenParameter,System.Threading.CancellationToken).userAccessTokenParameter'></a>

`userAccessTokenParameter` [UserAccessTokenParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserAccessTokenParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserAccessTokenParameter')

The name and lifetime of the new token\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.CreateAccessTokenAsync(DiGi.User.WebAPI.UI.Classes.UserAccessTokenParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the secret and the token description, or the status the request was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.GetAccessTokensAsync(System.Threading.CancellationToken)'></a>

## UserController\.GetAccessTokensAsync\(CancellationToken\) Method

Lists the signed\-in visitor's active personal access tokens \- names, scopes and expiry, never the secrets\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetAccessTokensAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.GetAccessTokensAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the token descriptions, or the status the read was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.GetMeAsync(System.Threading.CancellationToken)'></a>

## UserController\.GetMeAsync\(CancellationToken\) Method

Reads the stored record of the signed\-in visitor, for the name and email the header shows\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetMeAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.GetMeAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the user record, or an empty result when nobody is signed in\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.GetSessionAsync(System.Threading.CancellationToken)'></a>

## UserController\.GetSessionAsync\(CancellationToken\) Method

Introspects the current session, returning the identity and the token's issue and expiry times\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetSessionAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.GetSessionAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the session information, or an empty result when nobody is signed in\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.Login(string)'></a>

## UserController\.Login\(string\) Method

Returns the sign\-in page\.

Routed at the site root (`/login`) rather than under this controller, because it is a page a visitor is sent to and reads as an address, not one of the session endpoints below.

```csharp
public Microsoft.AspNetCore.Mvc.IActionResult Login(string? returnUrl=null);
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.Login(string).returnUrl'></a>

`returnUrl` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The page to return to once signed in\.

#### Returns
[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the sign\-in view\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.LoginAsync(DiGi.User.WebAPI.UI.Classes.UserLoginParameter,System.Threading.CancellationToken)'></a>

## UserController\.LoginAsync\(UserLoginParameter, CancellationToken\) Method

Exchanges a set of credentials for a session, storing the issued token in the host's session cookie\.

Nothing about which part of the credential was wrong survives this method. An unknown email, an account with no stored credential and a wrong password are one 401 to the service and stay one 401 here, so the page can only ever say that signing in failed.

The submitted password exists in the request body and in the relayed body, and nowhere else: it is never logged, never returned and never written into a view. Do not add request logging to this action.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> LoginAsync(DiGi.User.WebAPI.UI.Classes.UserLoginParameter? userLoginParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.LoginAsync(DiGi.User.WebAPI.UI.Classes.UserLoginParameter,System.Threading.CancellationToken).userLoginParameter'></a>

`userLoginParameter` [UserLoginParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserLoginParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserLoginParameter')

The submitted credentials\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.LoginAsync(DiGi.User.WebAPI.UI.Classes.UserLoginParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') that is empty on success, the session being carried in a cookie rather than in the body\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.LogoutAsync(System.Threading.CancellationToken)'></a>

## UserController\.LogoutAsync\(CancellationToken\) Method

Ends the session, clearing the host's cookie and asking the service to revoke the token\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> LogoutAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.LogoutAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') confirming that the session has ended\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.RefreshAsync(System.Threading.CancellationToken)'></a>

## UserController\.RefreshAsync\(CancellationToken\) Method

Carries the session forward by exchanging the presented token for a new one\.

This works only while the presented token is still valid: the service issues the new token for the identity carried by the old one, so a session that has already expired cannot be recovered and ends in signing out.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> RefreshAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.RefreshAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') that is empty on success, the renewed session being carried in the cookie\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.Relay(DiGi.User.WebAPI.UI.Classes.UserServiceResponse)'></a>

## UserController\.Relay\(UserServiceResponse\) Method

Turns a relayed response into the result this controller answers with\.

The upstream status is mirrored rather than reinterpreted: a 500 from the authentication service is a server fault, and answering it as a bad request would blame the caller for it.

Only a successful body is passed on. A failure body carries the service's own diagnostics - a trace identifier and its build number - which are of no use to the page and need not be published to whoever asked.

A 401 is relayed with the cookie left alone, deliberately. It means the presented token was not accepted, but not yet that the session is over: the caller is expected to try [RefreshAsync\(CancellationToken\)](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserController.RefreshAsync(System.Threading.CancellationToken) 'DiGi\.User\.WebAPI\.UI\.Classes\.UserController\.RefreshAsync\(System\.Threading\.CancellationToken\)') once, and clearing the cookie here would delete the very token that refresh has to present, turning every expiry into an immediate sign-out. Ending the session is [RefreshAsync\(CancellationToken\)](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserController.RefreshAsync(System.Threading.CancellationToken) 'DiGi\.User\.WebAPI\.UI\.Classes\.UserController\.RefreshAsync\(System\.Threading\.CancellationToken\)')'s to do, when the refresh itself is refused.

```csharp
private Microsoft.AspNetCore.Mvc.IActionResult Relay(DiGi.User.WebAPI.UI.Classes.UserServiceResponse? userServiceResponse);
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.Relay(DiGi.User.WebAPI.UI.Classes.UserServiceResponse).userServiceResponse'></a>

`userServiceResponse` [UserServiceResponse](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserServiceResponse 'DiGi\.User\.WebAPI\.UI\.Classes\.UserServiceResponse')

The relayed response\. This value can be null\.

#### Returns
[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')  
The result to answer with\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.RevokeAccessTokenAsync(DiGi.User.WebAPI.UI.Classes.UserAccessTokenRevokeParameter,System.Threading.CancellationToken)'></a>

## UserController\.RevokeAccessTokenAsync\(UserAccessTokenRevokeParameter, CancellationToken\) Method

Revokes one of the signed\-in visitor's personal access tokens\.

A JSON POST rather than a DELETE, like every write this relay accepts, so the JSON content-type check guards it too. A token of another user is never matched by the service and answers 404.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> RevokeAccessTokenAsync(DiGi.User.WebAPI.UI.Classes.UserAccessTokenRevokeParameter? userAccessTokenRevokeParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.RevokeAccessTokenAsync(DiGi.User.WebAPI.UI.Classes.UserAccessTokenRevokeParameter,System.Threading.CancellationToken).userAccessTokenRevokeParameter'></a>

`userAccessTokenRevokeParameter` [UserAccessTokenRevokeParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserAccessTokenRevokeParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserAccessTokenRevokeParameter')

The identifier of the token to revoke\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.RevokeAccessTokenAsync(DiGi.User.WebAPI.UI.Classes.UserAccessTokenRevokeParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') that is 200 when the token was revoked, or the status the request was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SetSettingsAsync(DiGi.User.WebAPI.UI.Classes.UserSettingsParameter,System.Threading.CancellationToken)'></a>

## UserController\.SetSettingsAsync\(UserSettingsParameter, CancellationToken\) Method

Changes the signed\-in visitor's settings \- their first and last name \- and answers the stored user record, for the page and the header to show\.

The service decides what is stored: it trims each name, clears a blank one, and refuses one that is too long or holds a control character with 400, which is relayed as it stands. The visitor changed is the one the session cookie names; nothing in the body can choose another.

A 401 is relayed with the cookie kept, like every read here: the page refreshes the session once and retries (`fetchWithAuth` in `user.js`).

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> SetSettingsAsync(DiGi.User.WebAPI.UI.Classes.UserSettingsParameter? userSettingsParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SetSettingsAsync(DiGi.User.WebAPI.UI.Classes.UserSettingsParameter,System.Threading.CancellationToken).userSettingsParameter'></a>

`userSettingsParameter` [UserSettingsParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserSettingsParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserSettingsParameter')

The submitted settings\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SetSettingsAsync(DiGi.User.WebAPI.UI.Classes.UserSettingsParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the stored user record, or the status the change was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.Settings()'></a>

## UserController\.Settings\(\) Method

Redirects the settings address to the Account tab, so the navigation link `~/settings` in a host's layout and every bookmark keep working\.

```csharp
public Microsoft.AspNetCore.Mvc.IActionResult Settings();
```

#### Returns
[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') that is a 302 redirect to `/settings/account`\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SettingsAccount()'></a>

## UserController\.SettingsAccount\(\) Method

Returns the Account tab: the profile of the signed\-in visitor \(first and last name\), and later the password, the sessions and the account deletion\.

```csharp
public Microsoft.AspNetCore.Mvc.IActionResult SettingsAccount();
```

#### Returns
[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the Account view, 404 when this host does not offer the tab, or a redirect to the sign\-in page carrying this address as `returnUrl`\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SettingsIntegrations()'></a>

## UserController\.SettingsIntegrations\(\) Method

Returns the Integrations tab: the personal access tokens for scripts and AI models, and later the AI permissions and the AI models \(D51\)\.

```csharp
public Microsoft.AspNetCore.Mvc.IActionResult SettingsIntegrations();
```

#### Returns
[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the Integrations view, 404 when this host does not offer the tab, or a redirect to the sign\-in page carrying this address as `returnUrl`\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SettingsNodes()'></a>

## UserController\.SettingsNodes\(\) Method

Returns the Nodes tab: the visitor's machines, running a calculation, the jobs and the activity\.

```csharp
public Microsoft.AspNetCore.Mvc.IActionResult SettingsNodes();
```

#### Returns
[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the Nodes view, 404 when this host does not offer the tab, or a redirect to the sign\-in page carrying this address as `returnUrl`\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SettingsNodesDownload()'></a>

## UserController\.SettingsNodesDownload\(\) Method

Returns the download page of the tray application, part of the Nodes tab\.

```csharp
public Microsoft.AspNetCore.Mvc.IActionResult SettingsNodesDownload();
```

#### Returns
[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the download view, 404 when this host does not offer the Nodes tab, or a redirect to the sign\-in page carrying this address as `returnUrl`\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SettingsNodesPair()'></a>

## UserController\.SettingsNodesPair\(\) Method

Returns the Nodes view in pairing mode \- the page the tray's pairing link opens with a `code` query\. The code itself is not read here: what the pairing panel does with it is DiGi\-Organization/DiGi\.User\.WebAPI\.UI\#5\.

```csharp
public Microsoft.AspNetCore.Mvc.IActionResult SettingsNodesPair();
```

#### Returns
[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the Nodes view with [Pairing](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.SettingsNodesModel.Pairing 'DiGi\.User\.WebAPI\.UI\.Classes\.SettingsNodesModel\.Pairing') set, 404 when this host does not offer the tab, or a redirect to the sign\-in page carrying this address as `returnUrl`\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SettingsPage(string)'></a>

## UserController\.SettingsPage\(string\) Method

Answers everything a settings tab route must answer before its view: 404 for a tab this host does not offer in [SettingsTabs](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserWebAPIUIOptions.SettingsTabs 'DiGi\.User\.WebAPI\.UI\.Classes\.UserWebAPIUIOptions\.SettingsTabs'), a redirect to the sign\-in page carrying this address as `returnUrl` when nobody is signed in, or null when the caller may return its view\.

The tab check comes first, so a tab the host does not list is a 404 whatever the visitor holds. The `returnUrl` is the path the visitor asked for with its query string - a pairing code or a job id survives the sign-in round trip that way - and [Login\(string\)](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserController.Login(string) 'DiGi\.User\.WebAPI\.UI\.Classes\.UserController\.Login\(string\)') accepts it only when `Url.IsLocalUrl` does, so it can never point at another site.

```csharp
private Microsoft.AspNetCore.Mvc.IActionResult? SettingsPage(string settingsTab);
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SettingsPage(string).settingsTab'></a>

`settingsTab` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The key of the tab, one of [SettingsTab](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.SettingsTab 'DiGi\.User\.WebAPI\.UI\.Constants\.SettingsTab')\.

#### Returns
[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')  
The result to answer with, or null when the caller returns its view\.

<a name='DiGi.User.WebAPI.UI.Classes.UserLoginParameter'></a>

## UserLoginParameter Class

The credentials a visitor submits on the sign\-in page, relayed to the user authentication service\.

These two property names are the wire contract of `POST /user/login` and must match `DiGi.User.Classes.UserLogin`. The relay reaches that service over HTTP only, so nothing checks them at compile time and a rename on either side fails silently - diff them by hand whenever either moves (Coding - WebAPI Contracts, section 5).

[Password](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserLoginParameter.Password 'DiGi\.User\.WebAPI\.UI\.Classes\.UserLoginParameter\.Password') is a secret in transit. It is never logged, never echoed back to the browser and never written into a view.

```csharp
public class UserLoginParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserLoginParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserLoginParameter.Email'></a>

## UserLoginParameter\.Email Property

Gets or sets the email address identifying the account\.

```csharp
public string? Email { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserLoginParameter.Password'></a>

## UserLoginParameter\.Password Property

Gets or sets the password submitted for the account\.

```csharp
public string? Password { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserServiceResponse'></a>

## UserServiceResponse Class

The outcome of a single request relayed to the user authentication service: the status it answered with, the body it carried, and the `Retry-After` header of an answer that names a wait\.

For authentication the status is the answer. A refused credential (401) has to stay distinct from a faulting service (500) and from a service that could not be reached at all, because collapsing them reports an outage to the visitor as a wrong password and hides it from everyone else.

The wait is carried as it arrived: a 429 for too many failed sign-in attempts (DiGi-Organization/DiGi.User.WebAPI#6) says how long, and the page repeats it rather than guessing a number of its own.

```csharp
public class UserServiceResponse
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserServiceResponse
### Constructors

<a name='DiGi.User.WebAPI.UI.Classes.UserServiceResponse.UserServiceResponse(int,string,string)'></a>

## UserServiceResponse\(int, string, string\) Constructor

Initializes a new instance of the [UserServiceResponse](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserServiceResponse 'DiGi\.User\.WebAPI\.UI\.Classes\.UserServiceResponse') class\.

```csharp
public UserServiceResponse(int statusCode, string? json=null, string? retryAfter=null);
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserServiceResponse.UserServiceResponse(int,string,string).statusCode'></a>

`statusCode` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The HTTP status code the service answered with\.

<a name='DiGi.User.WebAPI.UI.Classes.UserServiceResponse.UserServiceResponse(int,string,string).json'></a>

`json` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The response body, or null when the response carried none\.

<a name='DiGi.User.WebAPI.UI.Classes.UserServiceResponse.UserServiceResponse(int,string,string).retryAfter'></a>

`retryAfter` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The value of the response's `Retry-After` header, or null when it carried none\.
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserServiceResponse.Json'></a>

## UserServiceResponse\.Json Property

Gets the response body, or null when the response carried none\.

```csharp
public string? Json { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserServiceResponse.RetryAfter'></a>

## UserServiceResponse\.RetryAfter Property

Gets the value of the response's `Retry-After` header, or null when it carried none\.

```csharp
public string? RetryAfter { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserServiceResponse.StatusCode'></a>

## UserServiceResponse\.StatusCode Property

Gets the HTTP status code the service answered with\.

```csharp
public int StatusCode { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.UI.Classes.UserSettingsParameter'></a>

## UserSettingsParameter Class

The settings a signed\-in visitor submits on the settings page, relayed to the user authentication service\.

These two property names are the wire contract of `POST /user/settings` and must match `DiGi.User.WebAPI.Classes.UserSettings`. The relay reaches that service over HTTP only, so nothing checks them at compile time and a rename on either side fails silently - diff them by hand whenever either moves (Coding - WebAPI Contracts, section 5).

Trimming, clearing a blank name and the length limit are the service's to apply; the relay forwards the values as they came.

```csharp
public class UserSettingsParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserSettingsParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserSettingsParameter.FirstName'></a>

## UserSettingsParameter\.FirstName Property

Gets or sets the first name; blank or null clears it\.

```csharp
public string? FirstName { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserSettingsParameter.LastName'></a>

## UserSettingsParameter\.LastName Property

Gets or sets the last name; blank or null clears it\.

```csharp
public string? LastName { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserWebAPIUIOptions'></a>

## UserWebAPIUIOptions Class

The options a host sets for the shared settings pages this library serves \(D50\)\.

Registered by [InitializeAsync\(this IServiceCollection\)](DiGi.User.WebAPI.UI.md#DiGi.User.WebAPI.UI.Modify.InitializeAsync(thisMicrosoft.Extensions.DependencyInjection.IServiceCollection) 'DiGi\.User\.WebAPI\.UI\.Modify\.InitializeAsync\(this Microsoft\.Extensions\.DependencyInjection\.IServiceCollection\)'); a host changes them with `services.Configure<UserWebAPIUIOptions>(...)`.

```csharp
public class UserWebAPIUIOptions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserWebAPIUIOptions
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserWebAPIUIOptions.SettingsTabs'></a>

## UserWebAPIUIOptions\.SettingsTabs Property

Gets or sets the settings tabs this host offers: the keys of [SettingsTab](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.SettingsTab 'DiGi\.User\.WebAPI\.UI\.Constants\.SettingsTab')\. A tab that is not listed answers 404 and is missing from the tab bar; a host that sets nothing offers all three, so it behaves as it did before the tabs existed\.

```csharp
public string[] SettingsTabs { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')