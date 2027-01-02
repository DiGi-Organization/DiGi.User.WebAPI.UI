#### [DiGi\.User\.WebAPI\.UI](DiGi.User.WebAPI.UI.Overview.md 'DiGi\.User\.WebAPI\.UI\.Overview')

## DiGi\.User\.WebAPI\.UI Namespace
### Classes

<a name='DiGi.User.WebAPI.UI.Convert'></a>

## Convert Class

Conversions between the relayed responses of the upstream services and the results this library's controllers answer with\.

```csharp
public static class Convert
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Convert
### Methods

<a name='DiGi.User.WebAPI.UI.Convert.ToActionResult(thisDiGi.User.WebAPI.UI.Classes.UserServiceResponse,bool)'></a>

## Convert\.ToActionResult\(this UserServiceResponse, bool\) Method

Turns a relayed response into the result a controller of this library answers with\.

The upstream status is mirrored rather than reinterpreted: a 500 from the upstream service is a server fault, and answering it as a bad request would blame the caller for it.

Only a successful body is passed on, and the code and sentence ([RefusalJson\(this string, string\)](DiGi.User.WebAPI.UI.md#DiGi.User.WebAPI.UI.Query.RefusalJson(thisstring,string) 'DiGi\.User\.WebAPI\.UI\.Query\.RefusalJson\(this string, string\)')) of a 403 that says the account's plan does not include a script and, when a run was to be started, of a 400 or 409 that says which value or machine was refused. A failure body otherwise carries the upstream service's own diagnostics - a trace identifier and its build number - which are of no use to the page and need not be published to whoever asked.

A 401 is relayed with the session cookie left alone, deliberately. It means the presented token was not accepted, but not yet that the session is over: the caller is expected to try `user/session/refresh` once (`fetchWithAuth` in `user.js`), and clearing the cookie here would delete the very token that refresh has to present, turning every expiry into an immediate sign-out.

```csharp
public static Microsoft.AspNetCore.Mvc.IActionResult ToActionResult(this DiGi.User.WebAPI.UI.Classes.UserServiceResponse? userServiceResponse, bool isRunStart=false);
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Convert.ToActionResult(thisDiGi.User.WebAPI.UI.Classes.UserServiceResponse,bool).userServiceResponse'></a>

`userServiceResponse` [UserServiceResponse](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserServiceResponse 'DiGi\.User\.WebAPI\.UI\.Classes\.UserServiceResponse')

The relayed response\. This value can be null, in which case the upstream answered nothing at all\.

<a name='DiGi.User.WebAPI.UI.Convert.ToActionResult(thisDiGi.User.WebAPI.UI.Classes.UserServiceResponse,bool).isRunStart'></a>

`isRunStart` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the request was to start a run, so that the reason it was refused for is passed on\.

#### Returns
[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')  
The result to answer with: 503 when nothing was answered, the 200 body or such a refusal as JSON, or the upstream status without a body\.

<a name='DiGi.User.WebAPI.UI.Create'></a>

## Create Class

```csharp
public static class Create
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Create
### Methods

<a name='DiGi.User.WebAPI.UI.Create.UserTokenCookieOptions()'></a>

## Create\.UserTokenCookieOptions\(\) Method

Creates the options a host writes and deletes its session token cookie with\.

`HttpOnly` puts the token out of reach of every script on the page: the browser presents it on each request, but nothing running in the page can read, copy or forward it. `Secure` keeps it off a plaintext connection - local development is served over https as well, so this holds there too.

`SameSite=Lax` means a cross-site POST does not carry the cookie, which together with the JSON-only POST actions of [UserController](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserController 'DiGi\.User\.WebAPI\.UI\.Classes\.UserController') is what lets the relay accept a request without an antiforgery token. Relaxing it to `None` without adding one would open them to cross-site forgery.

<b>No <c>Domain</c>, deliberately.</b> The cookie is host-only: each host (gis.digiproject.uk, digi.digiproject.uk) keeps its own. Widening it to `.digiproject.uk` would send the session token to every subdomain, including the API and any other application behind the reverse proxy, and `SameSite=Lax` gives no protection between sibling subdomains (Coding - AI Assistant, section 3.4).

No expiry is set, so this is a session cookie. A token issued by the service lives one hour (`DiGi.User.WebAPI.Constants.Session.TokenLifetime`) and the signing key is regenerated whenever that host restarts, so a longer-lived cookie would only keep a dead token around to be refused.

A cookie is deleted by matching its name, path and domain, so the delete has to be given the same options as the append. That is why they are created here once rather than written out at each call site.

```csharp
public static Microsoft.AspNetCore.Http.CookieOptions UserTokenCookieOptions();
```

#### Returns
[Microsoft\.AspNetCore\.Http\.CookieOptions](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.cookieoptions 'Microsoft\.AspNetCore\.Http\.CookieOptions')  
The [Microsoft\.AspNetCore\.Http\.CookieOptions](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.cookieoptions 'Microsoft\.AspNetCore\.Http\.CookieOptions') used for the session token cookie\.

<a name='DiGi.User.WebAPI.UI.Modify'></a>

## Modify Class

```csharp
public static class Modify
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Modify
### Methods

<a name='DiGi.User.WebAPI.UI.Modify.InitializeAsync(thisMicrosoft.Extensions.DependencyInjection.IServiceCollection)'></a>

## Modify\.InitializeAsync\(this IServiceCollection\) Method

Registers the services of the sign\-in relay: the named HTTP client [HttpClientName](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.Default.HttpClientName 'DiGi\.User\.WebAPI\.UI\.Constants\.Default\.HttpClientName') used for every request to the user authentication service, with the short timeout [HttpClientTimeoutSeconds](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.Default.HttpClientTimeoutSeconds 'DiGi\.User\.WebAPI\.UI\.Constants\.Default\.HttpClientTimeoutSeconds'), and the options [UserWebAPIUIOptions](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserWebAPIUIOptions 'DiGi\.User\.WebAPI\.UI\.Classes\.UserWebAPIUIOptions') \(the settings tabs this host offers\) with their default of all three tabs\.

Called explicitly by each UI host from its `Program.cs`. This library is never deployed as a DiGi.WebAPI.WindowsService extension, whose reflection would otherwise find this method too: its [UserController](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserController 'DiGi\.User\.WebAPI\.UI\.Classes\.UserController') answers `user/login`, a route DiGi.User.WebAPI already serves on api.digiproject.uk.

```csharp
public static System.Threading.Tasks.Task InitializeAsync(this Microsoft.Extensions.DependencyInjection.IServiceCollection? serviceCollection);
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Modify.InitializeAsync(thisMicrosoft.Extensions.DependencyInjection.IServiceCollection).serviceCollection'></a>

`serviceCollection` [Microsoft\.Extensions\.DependencyInjection\.IServiceCollection](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection 'Microsoft\.Extensions\.DependencyInjection\.IServiceCollection')

The service collection of the host\. This value can be null\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that completes when the services are registered\.

<a name='DiGi.User.WebAPI.UI.Modify.RequireSessionAsync(thisMicrosoft.AspNetCore.Mvc.Controller,System.Net.Http.IHttpClientFactory,System.Threading.CancellationToken)'></a>

## Modify\.RequireSessionAsync\(this Controller, IHttpClientFactory, CancellationToken\) Method

Answers for a page that needs a session what must be answered before its view, so that the page is never rendered for a session the user service refuses\. The presence of the cookie is not enough: it outlives the token in it\.

No session, or one that ended: a redirect to the sign-in page carrying the asked address, query string included, as `returnUrl`; for an ended one the cookie is deleted and the page is told why ([Ended](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.SignInReason.Ended 'DiGi\.User\.WebAPI\.UI\.Constants\.SignInReason\.Ended')). A service that cannot say: 503 with a page to try again from, the cookie kept.

Whatever the answer is, it is not stored by the browser, so Back after a log out does not bring the page up from a cache.

For pages only. A JSON route relays the token and answers 401 by itself.

```csharp
public static System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult?> RequireSessionAsync(this Microsoft.AspNetCore.Mvc.Controller? controller, System.Net.Http.IHttpClientFactory? httpClientFactory, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Modify.RequireSessionAsync(thisMicrosoft.AspNetCore.Mvc.Controller,System.Net.Http.IHttpClientFactory,System.Threading.CancellationToken).controller'></a>

`controller` [Microsoft\.AspNetCore\.Mvc\.Controller](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controller 'Microsoft\.AspNetCore\.Mvc\.Controller')

The controller answering the request\. This value can be null\.

<a name='DiGi.User.WebAPI.UI.Modify.RequireSessionAsync(thisMicrosoft.AspNetCore.Mvc.Controller,System.Net.Http.IHttpClientFactory,System.Threading.CancellationToken).httpClientFactory'></a>

`httpClientFactory` [System\.Net\.Http\.IHttpClientFactory](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.ihttpclientfactory 'System\.Net\.Http\.IHttpClientFactory')

The factory the [HttpClientName](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.Default.HttpClientName 'DiGi\.User\.WebAPI\.UI\.Constants\.Default\.HttpClientName') client is created from\. This value can be null\.

<a name='DiGi.User.WebAPI.UI.Modify.RequireSessionAsync(thisMicrosoft.AspNetCore.Mvc.Controller,System.Net.Http.IHttpClientFactory,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The result to answer with, or null when the caller may return its view\.

<a name='DiGi.User.WebAPI.UI.Modify.UpdateUserSessionStateAsync(thisMicrosoft.AspNetCore.Http.HttpContext,System.Net.Http.IHttpClientFactory,System.Threading.CancellationToken)'></a>

## Modify\.UpdateUserSessionStateAsync\(this HttpContext, IHttpClientFactory, CancellationToken\) Method

Checks the session a request presents, keeps the answer for the layout \([IsSignedIn\(this HttpContext\)](DiGi.User.WebAPI.UI.md#DiGi.User.WebAPI.UI.Query.IsSignedIn(thisMicrosoft.AspNetCore.Http.HttpContext) 'DiGi\.User\.WebAPI\.UI\.Query\.IsSignedIn\(this Microsoft\.AspNetCore\.Http\.HttpContext\)')\), and deletes the session cookie when the service refuses it\.

The cookie stays when the service could not say: see [UserSessionStateAsync\(this HttpContext, IHttpClientFactory, CancellationToken\)](DiGi.User.WebAPI.UI.md#DiGi.User.WebAPI.UI.Query.UserSessionStateAsync(thisMicrosoft.AspNetCore.Http.HttpContext,System.Net.Http.IHttpClientFactory,System.Threading.CancellationToken) 'DiGi\.User\.WebAPI\.UI\.Query\.UserSessionStateAsync\(this Microsoft\.AspNetCore\.Http\.HttpContext, System\.Net\.Http\.IHttpClientFactory, System\.Threading\.CancellationToken\)').

```csharp
public static System.Threading.Tasks.Task<DiGi.User.WebAPI.UI.Enums.UserSessionState> UpdateUserSessionStateAsync(this Microsoft.AspNetCore.Http.HttpContext? httpContext, System.Net.Http.IHttpClientFactory? httpClientFactory, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Modify.UpdateUserSessionStateAsync(thisMicrosoft.AspNetCore.Http.HttpContext,System.Net.Http.IHttpClientFactory,System.Threading.CancellationToken).httpContext'></a>

`httpContext` [Microsoft\.AspNetCore\.Http\.HttpContext](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.httpcontext 'Microsoft\.AspNetCore\.Http\.HttpContext')

The request and its response\. This value can be null\.

<a name='DiGi.User.WebAPI.UI.Modify.UpdateUserSessionStateAsync(thisMicrosoft.AspNetCore.Http.HttpContext,System.Net.Http.IHttpClientFactory,System.Threading.CancellationToken).httpClientFactory'></a>

`httpClientFactory` [System\.Net\.Http\.IHttpClientFactory](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.ihttpclientfactory 'System\.Net\.Http\.IHttpClientFactory')

The factory the [HttpClientName](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.Default.HttpClientName 'DiGi\.User\.WebAPI\.UI\.Constants\.Default\.HttpClientName') client is created from\. This value can be null\.

<a name='DiGi.User.WebAPI.UI.Modify.UpdateUserSessionStateAsync(thisMicrosoft.AspNetCore.Http.HttpContext,System.Net.Http.IHttpClientFactory,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[UserSessionState](DiGi.User.WebAPI.UI.Enums.md#DiGi.User.WebAPI.UI.Enums.UserSessionState 'DiGi\.User\.WebAPI\.UI\.Enums\.UserSessionState')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The state of the session\.

<a name='DiGi.User.WebAPI.UI.Query'></a>

## Query Class

```csharp
public static class Query
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Query
### Methods

<a name='DiGi.User.WebAPI.UI.Query.ClientAddress(thisMicrosoft.AspNetCore.Http.HttpContext)'></a>

## Query\.ClientAddress\(this HttpContext\) Method

The address of the browser a request came from, as the sign\-in relay passes it on to the user authentication service \([ClientAddressHeaderName](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.Default.ClientAddressHeaderName 'DiGi\.User\.WebAPI\.UI\.Constants\.Default\.ClientAddressHeaderName')\)\.

The `CF-Connecting-IP` the request carries: Cloudflare, in front of every public host, sets it to the address it received the request from and refuses a request that already carries one, so a browser cannot choose it. Without one - a request that did not pass Cloudflare - the address of the connection. `X-Forwarded-For` is never read: Cloudflare appends to a value the browser sent, so its first entry is the browser's own choice (DiGi-Organization/DiGi.User.WebAPI.UI#18).

IPv4-mapped IPv6 is answered in its plain IPv4 form, so one browser is one address to the service.

```csharp
public static string? ClientAddress(this Microsoft.AspNetCore.Http.HttpContext? httpContext);
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Query.ClientAddress(thisMicrosoft.AspNetCore.Http.HttpContext).httpContext'></a>

`httpContext` [Microsoft\.AspNetCore\.Http\.HttpContext](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.httpcontext 'Microsoft\.AspNetCore\.Http\.HttpContext')

The request\. This value can be null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The browser's address, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when the request names none\.

<a name='DiGi.User.WebAPI.UI.Query.IsSessionRequired(thisMicrosoft.AspNetCore.Http.HttpContext)'></a>

## Query\.IsSessionRequired\(this HttpContext\) Method

Whether the page being rendered needs a session, which [RequireSessionAsync\(this Controller, IHttpClientFactory, CancellationToken\)](DiGi.User.WebAPI.UI.md#DiGi.User.WebAPI.UI.Modify.RequireSessionAsync(thisMicrosoft.AspNetCore.Mvc.Controller,System.Net.Http.IHttpClientFactory,System.Threading.CancellationToken) 'DiGi\.User\.WebAPI\.UI\.Modify\.RequireSessionAsync\(this Microsoft\.AspNetCore\.Mvc\.Controller, System\.Net\.Http\.IHttpClientFactory, System\.Threading\.CancellationToken\)') confirmed for it\.

A layout writes it as `data-digi-session="required"` on its `body`: `wwwroot/js/user.js` leaves such a page for the sign-in page when the session ends, and leaves any other page where it is.

```csharp
public static bool IsSessionRequired(this Microsoft.AspNetCore.Http.HttpContext? httpContext);
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Query.IsSessionRequired(thisMicrosoft.AspNetCore.Http.HttpContext).httpContext'></a>

`httpContext` [Microsoft\.AspNetCore\.Http\.HttpContext](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.httpcontext 'Microsoft\.AspNetCore\.Http\.HttpContext')

The request\. This value can be null\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the page needs a session\.

<a name='DiGi.User.WebAPI.UI.Query.IsSignedIn(thisMicrosoft.AspNetCore.Http.HttpContext)'></a>

## Query\.IsSignedIn\(this HttpContext\) Method

Whether a layout shows the visitor as signed in\.

A request that checked the session ([UpdateUserSessionStateAsync\(this HttpContext, IHttpClientFactory, CancellationToken\)](DiGi.User.WebAPI.UI.md#DiGi.User.WebAPI.UI.Modify.UpdateUserSessionStateAsync(thisMicrosoft.AspNetCore.Http.HttpContext,System.Net.Http.IHttpClientFactory,System.Threading.CancellationToken) 'DiGi\.User\.WebAPI\.UI\.Modify\.UpdateUserSessionStateAsync\(this Microsoft\.AspNetCore\.Http\.HttpContext, System\.Net\.Http\.IHttpClientFactory, System\.Threading\.CancellationToken\)')) answers by what it found. Any other request answers by the presence of the session cookie and asks nothing: a public page makes no call for its header, and `wwwroot/js/user.js` corrects the header when the session turns out to have ended.

For display only. A page or an action that needs a session checks it with [RequireSessionAsync\(this Controller, IHttpClientFactory, CancellationToken\)](DiGi.User.WebAPI.UI.md#DiGi.User.WebAPI.UI.Modify.RequireSessionAsync(thisMicrosoft.AspNetCore.Mvc.Controller,System.Net.Http.IHttpClientFactory,System.Threading.CancellationToken) 'DiGi\.User\.WebAPI\.UI\.Modify\.RequireSessionAsync\(this Microsoft\.AspNetCore\.Mvc\.Controller, System\.Net\.Http\.IHttpClientFactory, System\.Threading\.CancellationToken\)') or relays the token.

```csharp
public static bool IsSignedIn(this Microsoft.AspNetCore.Http.HttpContext? httpContext);
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Query.IsSignedIn(thisMicrosoft.AspNetCore.Http.HttpContext).httpContext'></a>

`httpContext` [Microsoft\.AspNetCore\.Http\.HttpContext](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.httpcontext 'Microsoft\.AspNetCore\.Http\.HttpContext')

The request\. This value can be null\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the header shows the signed\-in visitor\.

<a name='DiGi.User.WebAPI.UI.Query.MessageString(thisstring)'></a>

## Query\.MessageString\(this string\) Method

Reads the sentence a service refused a request with, the `Message` property of its body\.

Only this one property is read, so that a refusal reaches the page with the service's words and without the rest of its body. The name is matched case-insensitively, as ASP.NET Core serializes it camelCase.

```csharp
public static string? MessageString(this string? json);
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Query.MessageString(thisstring).json'></a>

`json` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The response body to read\. This value can be null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The message, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when the body carries none\.

<a name='DiGi.User.WebAPI.UI.Query.RefusalJson(thisstring,string)'></a>

## Query\.RefusalJson\(this string, string\) Method

Reads the body of a refusal with one known code, and rebuilds it with its code and its sentence only\.

The sentence of such a refusal is written for the user, who cannot tell from the status alone what to change or whom to ask. The rest of the upstream body is dropped, as for every other failure.

```csharp
public static string? RefusalJson(this string? json, string code);
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Query.RefusalJson(thisstring,string).json'></a>

`json` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The response body to read\. This value can be null\.

<a name='DiGi.User.WebAPI.UI.Query.RefusalJson(thisstring,string).code'></a>

`code` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The code the refusal must have\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The body with `Code` and `Message`, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when the body is not such a refusal\.

<a name='DiGi.User.WebAPI.UI.Query.ResultFileName(string,string,string,string)'></a>

## Query\.ResultFileName\(string, string, string, string\) Method

Names a result file of a workflow, the way the Nodes tab lists it: the file name the script gave it, or for a list of objects, which has none, the workflow, the output and the start of the identifier\.

`nodeResultFileName` of `wwwroot/js/user.js` follows the same rule, so a file is called the same in the list, in the save window and in the zip.

```csharp
public static string ResultFileName(string? workflowName, string? outputName, string? sha256, string? fileName=null);
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Query.ResultFileName(string,string,string,string).workflowName'></a>

`workflowName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the workflow\. This value can be null\.

<a name='DiGi.User.WebAPI.UI.Query.ResultFileName(string,string,string,string).outputName'></a>

`outputName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the output\. This value can be null\.

<a name='DiGi.User.WebAPI.UI.Query.ResultFileName(string,string,string,string).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The identifier of the artifact\. This value can be null\.

<a name='DiGi.User.WebAPI.UI.Query.ResultFileName(string,string,string,string).fileName'></a>

`fileName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file name of an artifact that is a file, or null for a list of objects\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The name, without the `.gz` of the stored file and with no character a file name may not hold\.

<a name='DiGi.User.WebAPI.UI.Query.SignInNotice(thisstring)'></a>

## Query\.SignInNotice\(this string\) Method

The sentence the sign\-in page shows for a `reason` it was opened with\.

The words are fixed here and the value itself is never shown, so an address cannot put words of its own on the sign-in page.

```csharp
public static string? SignInNotice(this string? reason);
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Query.SignInNotice(thisstring).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reason, one of [SignInReason](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.SignInReason 'DiGi\.User\.WebAPI\.UI\.Constants\.SignInReason')\. This value can be null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The sentence, or null for no reason or an unknown one\.

<a name='DiGi.User.WebAPI.UI.Query.TokenString(thisstring)'></a>

## Query\.TokenString\(this string\) Method

Reads the session token out of the body a login or refresh answered with\.

The user authentication service returns an anonymous object for both, which ASP.NET Core serializes camelCase, so the property is matched case-insensitively rather than against the spelling either side happens to use today.

A body that is missing, is not an object, or carries no usable token collapses to [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null'): "no token" and "a body that made no sense" are the same failure to sign in, and neither is worth telling the visitor apart.

```csharp
public static string? TokenString(this string? json);
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Query.TokenString(thisstring).json'></a>

`json` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The response body to read\. This value can be null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The session token, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when the body carries none\.

<a name='DiGi.User.WebAPI.UI.Query.TryGetModelKey(thisstring,string)'></a>

## Query\.TryGetModelKey\(this string, string\) Method

Checks an API key a visitor typed before it is sealed, without the blanks around it\.

A key with a control character, shorter than [KeyCharacterCount\_Minimum](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.UserModel.KeyCharacterCount_Minimum 'DiGi\.User\.WebAPI\.UI\.Constants\.UserModel\.KeyCharacterCount\_Minimum') characters or longer than [KeyByteCount\_Maximum](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.UserModel.KeyByteCount_Maximum 'DiGi\.User\.WebAPI\.UI\.Constants\.UserModel\.KeyByteCount\_Maximum') UTF-8 bytes is refused.

```csharp
public static bool TryGetModelKey(this string? value, out string? key);
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Query.TryGetModelKey(thisstring,string).value'></a>

`value` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The key as typed\.

<a name='DiGi.User.WebAPI.UI.Query.TryGetModelKey(thisstring,string).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The key without the blanks around it, or null when it is refused\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the key can be sealed; otherwise, false\.

<a name='DiGi.User.WebAPI.UI.Query.TryGetUserEmail(thisstring,string)'></a>

## Query\.TryGetUserEmail\(this string, string\) Method

Reads the email from the answer of the session route of the user service\.

```csharp
public static bool TryGetUserEmail(this string? json, out string? email);
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Query.TryGetUserEmail(thisstring,string).json'></a>

`json` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The answer of the service: a JSON object naming the account\.

<a name='DiGi.User.WebAPI.UI.Query.TryGetUserEmail(thisstring,string).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the account, or null when the text names none\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the text names an account; otherwise, false, also for a text that is not such an object\.

<a name='DiGi.User.WebAPI.UI.Query.TryGetUserModelProvider(thisstring,System.Guid,string)'></a>

## Query\.TryGetUserModelProvider\(this string, Guid, string\) Method

Finds the service of one connection in the answer of `GET user/models`\.

```csharp
public static bool TryGetUserModelProvider(this string? json, System.Guid id, out string? provider);
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Query.TryGetUserModelProvider(thisstring,System.Guid,string).json'></a>

`json` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The answer of the service: a JSON array of connections\.

<a name='DiGi.User.WebAPI.UI.Query.TryGetUserModelProvider(thisstring,System.Guid,string).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the connection\.

<a name='DiGi.User.WebAPI.UI.Query.TryGetUserModelProvider(thisstring,System.Guid,string).provider'></a>

`provider` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The service of the connection as it is stored, or null when it has none \(a model on the visitor's computer\) or was not found\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the list holds the connection; otherwise, false, also for a text that is not such a list\.

<a name='DiGi.User.WebAPI.UI.Query.UserEmailAsync(thisMicrosoft.AspNetCore.Http.HttpContext,System.Net.Http.IHttpClientFactory,System.Threading.CancellationToken)'></a>

## Query\.UserEmailAsync\(this HttpContext, IHttpClientFactory, CancellationToken\) Method

Asynchronously resolves the signed\-in visitor of a request: asks the user authentication service \([UserSessionUri](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.Default.UserSessionUri 'DiGi\.User\.WebAPI\.UI\.Constants\.Default\.UserSessionUri')\) about the token in the host's session cookie and returns the email the session belongs to\.

Fails closed. No cookie answers [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') without asking anything; a token the service refuses (expired, revoked, signed by a key the service no longer holds), a service that cannot be reached or times out, and an answer with no email all answer [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') too. Every caller treats [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') as "not signed in", so an outage never lets anybody in.

A cancellation requested through [cancellationToken](DiGi.User.WebAPI.UI.md#DiGi.User.WebAPI.UI.Query.UserEmailAsync(thisMicrosoft.AspNetCore.Http.HttpContext,System.Net.Http.IHttpClientFactory,System.Threading.CancellationToken).cancellationToken 'DiGi\.User\.WebAPI\.UI\.Query\.UserEmailAsync\(this Microsoft\.AspNetCore\.Http\.HttpContext, System\.Net\.Http\.IHttpClientFactory, System\.Threading\.CancellationToken\)\.cancellationToken') is rethrown.

The token itself stays with the caller ([UserTokenString\(this HttpContext\)](DiGi.User.WebAPI.UI.md#DiGi.User.WebAPI.UI.Query.UserTokenString(thisMicrosoft.AspNetCore.Http.HttpContext) 'DiGi\.User\.WebAPI\.UI\.Query\.UserTokenString\(this Microsoft\.AspNetCore\.Http\.HttpContext\)')): a host acting for the user presents it to the API as `Bearer`, so it can read only what the user could read (Coding - AI Assistant, section 1).

```csharp
public static System.Threading.Tasks.Task<string?> UserEmailAsync(this Microsoft.AspNetCore.Http.HttpContext? httpContext, System.Net.Http.IHttpClientFactory? httpClientFactory, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Query.UserEmailAsync(thisMicrosoft.AspNetCore.Http.HttpContext,System.Net.Http.IHttpClientFactory,System.Threading.CancellationToken).httpContext'></a>

`httpContext` [Microsoft\.AspNetCore\.Http\.HttpContext](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.httpcontext 'Microsoft\.AspNetCore\.Http\.HttpContext')

The request\. This value can be null\.

<a name='DiGi.User.WebAPI.UI.Query.UserEmailAsync(thisMicrosoft.AspNetCore.Http.HttpContext,System.Net.Http.IHttpClientFactory,System.Threading.CancellationToken).httpClientFactory'></a>

`httpClientFactory` [System\.Net\.Http\.IHttpClientFactory](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.ihttpclientfactory 'System\.Net\.Http\.IHttpClientFactory')

The factory the [HttpClientName](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.Default.HttpClientName 'DiGi\.User\.WebAPI\.UI\.Constants\.Default\.HttpClientName') client is created from\. This value can be null\.

<a name='DiGi.User.WebAPI.UI.Query.UserEmailAsync(thisMicrosoft.AspNetCore.Http.HttpContext,System.Net.Http.IHttpClientFactory,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The email of the signed\-in visitor, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when nobody is signed in or the session cannot be confirmed\.

<a name='DiGi.User.WebAPI.UI.Query.UserServiceResponseAsync(thisSystem.Net.Http.HttpClient,System.Net.Http.HttpMethod,string,string,object,System.Threading.CancellationToken)'></a>

## Query\.UserServiceResponseAsync\(this HttpClient, HttpMethod, string, string, object, CancellationToken\) Method

Asynchronously relays a request to the user authentication service, and reads back the status it answered with together with the body it returned\.

[null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') is returned for the failures that carry no status at all: no client, no method, no URL, the service unreachable or timing out. Those are the cases where nothing was answered, as opposed to something being refused - see [UserServiceResponse](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserServiceResponse 'DiGi\.User\.WebAPI\.UI\.Classes\.UserServiceResponse').

A cancellation requested through [cancellationToken](DiGi.User.WebAPI.UI.md#DiGi.User.WebAPI.UI.Query.UserServiceResponseAsync(thisSystem.Net.Http.HttpClient,System.Net.Http.HttpMethod,string,string,object,System.Threading.CancellationToken).cancellationToken 'DiGi\.User\.WebAPI\.UI\.Query\.UserServiceResponseAsync\(this System\.Net\.Http\.HttpClient, System\.Net\.Http\.HttpMethod, string, string, object, System\.Threading\.CancellationToken\)\.cancellationToken') is rethrown rather than reported as an unreachable service: the caller asked to stop, nothing failed.

The token is attached as `Authorization: Bearer` when one is given, and omitted entirely when it is not, so the same method serves an anonymous sign-in and an authenticated read.

```csharp
public static System.Threading.Tasks.Task<DiGi.User.WebAPI.UI.Classes.UserServiceResponse?> UserServiceResponseAsync(this System.Net.Http.HttpClient? httpClient, System.Net.Http.HttpMethod? httpMethod, string? requestUri, string? bearerToken, object? body=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Query.UserServiceResponseAsync(thisSystem.Net.Http.HttpClient,System.Net.Http.HttpMethod,string,string,object,System.Threading.CancellationToken).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The HTTP client used for the request\. This value can be null\.

<a name='DiGi.User.WebAPI.UI.Query.UserServiceResponseAsync(thisSystem.Net.Http.HttpClient,System.Net.Http.HttpMethod,string,string,object,System.Threading.CancellationToken).httpMethod'></a>

`httpMethod` [System\.Net\.Http\.HttpMethod](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpmethod 'System\.Net\.Http\.HttpMethod')

The HTTP method to use\. This value can be null\.

<a name='DiGi.User.WebAPI.UI.Query.UserServiceResponseAsync(thisSystem.Net.Http.HttpClient,System.Net.Http.HttpMethod,string,string,object,System.Threading.CancellationToken).requestUri'></a>

`requestUri` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The URL to relay to\. This value can be null\.

<a name='DiGi.User.WebAPI.UI.Query.UserServiceResponseAsync(thisSystem.Net.Http.HttpClient,System.Net.Http.HttpMethod,string,string,object,System.Threading.CancellationToken).bearerToken'></a>

`bearerToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The session token to present, or null to make the request anonymously\.

<a name='DiGi.User.WebAPI.UI.Query.UserServiceResponseAsync(thisSystem.Net.Http.HttpClient,System.Net.Http.HttpMethod,string,string,object,System.Threading.CancellationToken).body'></a>

`body` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')

The JSON body \- [UserLoginParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserLoginParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserLoginParameter') for a sign\-in, [UserSettingsParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserSettingsParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserSettingsParameter') for a settings change \- or null to send no body\. Serialized by its runtime type\.

<a name='DiGi.User.WebAPI.UI.Query.UserServiceResponseAsync(thisSystem.Net.Http.HttpClient,System.Net.Http.HttpMethod,string,string,object,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[UserServiceResponse](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserServiceResponse 'DiGi\.User\.WebAPI\.UI\.Classes\.UserServiceResponse')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The status and body the service answered with, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when it answered nothing at all\.

<a name='DiGi.User.WebAPI.UI.Query.UserSessionStateAsync(thisMicrosoft.AspNetCore.Http.HttpContext,System.Net.Http.IHttpClientFactory,System.Threading.CancellationToken)'></a>

## Query\.UserSessionStateAsync\(this HttpContext, IHttpClientFactory, CancellationToken\) Method

Asks the user service whether it still accepts the session a request presents\.

Only a 401 ends a session. Every other failure - a 403 of the edge proxy, a limit, a failing or unreachable service - says nothing about the token and answers [Unavailable](DiGi.User.WebAPI.UI.Enums.md#DiGi.User.WebAPI.UI.Enums.UserSessionState.Unavailable 'DiGi\.User\.WebAPI\.UI\.Enums\.UserSessionState\.Unavailable'), so an outage signs nobody out.

Asked on every call, never remembered: a revoked session must not outlive its revocation here.

```csharp
public static System.Threading.Tasks.Task<DiGi.User.WebAPI.UI.Enums.UserSessionState> UserSessionStateAsync(this Microsoft.AspNetCore.Http.HttpContext? httpContext, System.Net.Http.IHttpClientFactory? httpClientFactory, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Query.UserSessionStateAsync(thisMicrosoft.AspNetCore.Http.HttpContext,System.Net.Http.IHttpClientFactory,System.Threading.CancellationToken).httpContext'></a>

`httpContext` [Microsoft\.AspNetCore\.Http\.HttpContext](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.httpcontext 'Microsoft\.AspNetCore\.Http\.HttpContext')

The request whose session cookie is read\. This value can be null\.

<a name='DiGi.User.WebAPI.UI.Query.UserSessionStateAsync(thisMicrosoft.AspNetCore.Http.HttpContext,System.Net.Http.IHttpClientFactory,System.Threading.CancellationToken).httpClientFactory'></a>

`httpClientFactory` [System\.Net\.Http\.IHttpClientFactory](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.ihttpclientfactory 'System\.Net\.Http\.IHttpClientFactory')

The factory the [HttpClientName](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.Default.HttpClientName 'DiGi\.User\.WebAPI\.UI\.Constants\.Default\.HttpClientName') client is created from\. This value can be null\.

<a name='DiGi.User.WebAPI.UI.Query.UserSessionStateAsync(thisMicrosoft.AspNetCore.Http.HttpContext,System.Net.Http.IHttpClientFactory,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[UserSessionState](DiGi.User.WebAPI.UI.Enums.md#DiGi.User.WebAPI.UI.Enums.UserSessionState 'DiGi\.User\.WebAPI\.UI\.Enums\.UserSessionState')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The state of the session; [None](DiGi.User.WebAPI.UI.Enums.md#DiGi.User.WebAPI.UI.Enums.UserSessionState.None 'DiGi\.User\.WebAPI\.UI\.Enums\.UserSessionState\.None'), without asking, when the request carries no session cookie\.

<a name='DiGi.User.WebAPI.UI.Query.UserTokenString(thisMicrosoft.AspNetCore.Http.HttpContext)'></a>

## Query\.UserTokenString\(this HttpContext\) Method

Reads the visitor's session token out of the host's session cookie [UserTokenCookieName](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.Default.UserTokenCookieName 'DiGi\.User\.WebAPI\.UI\.Constants\.Default\.UserTokenCookieName')\.

Only the server can call this: the cookie is HttpOnly, so no script on the page can read the same value.

```csharp
public static string? UserTokenString(this Microsoft.AspNetCore.Http.HttpContext? httpContext);
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Query.UserTokenString(thisMicrosoft.AspNetCore.Http.HttpContext).httpContext'></a>

`httpContext` [Microsoft\.AspNetCore\.Http\.HttpContext](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.httpcontext 'Microsoft\.AspNetCore\.Http\.HttpContext')

The request\. This value can be null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The session token, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when the request carries no usable cookie\.