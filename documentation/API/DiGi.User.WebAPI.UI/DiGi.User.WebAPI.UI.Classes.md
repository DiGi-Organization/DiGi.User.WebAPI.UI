#### [DiGi\.User\.WebAPI\.UI](DiGi.User.WebAPI.UI.Overview.md 'DiGi\.User\.WebAPI\.UI\.Overview')

## DiGi\.User\.WebAPI\.UI\.Classes Namespace
### Classes

<a name='DiGi.User.WebAPI.UI.Classes.AssistantSettingParameter'></a>

## AssistantSettingParameter Class

One setting of the AI assistant: what the browser posts to `POST /user/assistant/settings` and the relay sends on unchanged\.

The property names are the wire contract of `AssistantSettingParameter` of DiGi.User.WebAPI. The relay reaches that service over HTTP only, so nothing checks them at compile time and a rename on either side fails silently: diff them by hand whenever either moves (Coding - WebAPI Contracts, section 5).

```csharp
public class AssistantSettingParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → AssistantSettingParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.AssistantSettingParameter.Key'></a>

## AssistantSettingParameter\.Key Property

Gets or sets the name of the setting\.

```csharp
public string? Key { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.AssistantSettingParameter.Value'></a>

## AssistantSettingParameter\.Value Property

Gets or sets the new value; null resets the setting\.

```csharp
public System.Nullable<long> Value { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.NodesController'></a>

## NodesController Class

Controller relaying the node routes of the Nodes tab \(`user/nodes`\) to the DiGi Node service \(DiGi\.Node\.WebAPI\), so the browser never talks to the service directly\.

The relay adds the `Bearer` header from the host's session cookie and renames the path; nothing else. No check, text or calculation lives only here or in the page (D63): every verdict and every message comes from the service, and this controller forwards the request and mirrors the answer. The exception for the `user/models` routes (key encryption, D110) is deliberately not part of this relay.

Every POST action accepts `application/json` only, answering 415 otherwise: an HTML form can send only `application/x-www-form-urlencoded`, `multipart/form-data` or `text/plain`, and a script on another origin cannot send JSON without a CORS preflight, which this host never grants. Together with the `SameSite=Lax` cookie ([UserTokenCookieOptions\(\)](DiGi.User.WebAPI.UI.md#DiGi.User.WebAPI.UI.Create.UserTokenCookieOptions() 'DiGi\.User\.WebAPI\.UI\.Create\.UserTokenCookieOptions\(\)')) this is the CSRF defence of these actions; they carry no antiforgery token. Pages post `{}` where an action needs no body. A state change is a POST even where the upstream verb is a DELETE (`user/nodes/remove`), so the JSON content-type check guards it too.

The upstream request is built here: no header of the browser reaches it, `X-DiGi-Subject` and `X-DiGi-Client-IP` included. The body property names are the upstream's own wire names (`IsDefault`, `UserCode`, `PackageId`, ...), serialized under their declared names with `JsonSerializerOptions.Default` - never the camelCase rename of `JsonSerializerDefaults.Web` - and the upstream keeps only the members its contract declares.

Answers follow `Convert.ToActionResult`: a 200 body is passed through, every other status is mirrored without a body (but for a plan refusal, which keeps its code and sentence), and an upstream that answers nothing at all is 503. The exceptions are a downloaded artifact and the zip of a workflow's result files, which are streamed, always as an attachment with `X-Content-Type-Options: nosniff`. The session cookie is never touched, and no GET route changes anything.

```csharp
public class NodesController : Microsoft.AspNetCore.Mvc.Controller
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.AspNetCore\.Mvc\.ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase 'Microsoft\.AspNetCore\.Mvc\.ControllerBase') → [Microsoft\.AspNetCore\.Mvc\.Controller](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controller 'Microsoft\.AspNetCore\.Mvc\.Controller') → NodesController
### Constructors

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.NodesController(System.Net.Http.IHttpClientFactory)'></a>

## NodesController\(IHttpClientFactory\) Constructor

Initializes a new instance of the [NodesController](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.NodesController 'DiGi\.User\.WebAPI\.UI\.Classes\.NodesController') class\.

```csharp
public NodesController(System.Net.Http.IHttpClientFactory httpClientFactory);
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.NodesController(System.Net.Http.IHttpClientFactory).httpClientFactory'></a>

`httpClientFactory` [System\.Net\.Http\.IHttpClientFactory](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.ihttpclientfactory 'System\.Net\.Http\.IHttpClientFactory')

The HTTP client factory the [HttpClientName](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.Default.HttpClientName 'DiGi\.User\.WebAPI\.UI\.Constants\.Default\.HttpClientName') client is created from\.
### Methods

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.ApproveJobAsync(DiGi.User.WebAPI.UI.Classes.UserNodeApprovalParameter,System.Threading.CancellationToken)'></a>

## NodesController\.ApproveJobAsync\(UserNodeApprovalParameter, CancellationToken\) Method

Runs a job of an AI model that waits for the user's answer \(19 §5\)\. The upstream checks access, fit, limits, the pause switch and the rules again\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ApproveJobAsync(DiGi.User.WebAPI.UI.Classes.UserNodeApprovalParameter? userNodeApprovalParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.ApproveJobAsync(DiGi.User.WebAPI.UI.Classes.UserNodeApprovalParameter,System.Threading.CancellationToken).userNodeApprovalParameter'></a>

`userNodeApprovalParameter` [UserNodeApprovalParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeApprovalParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeApprovalParameter')

The waiting job, the machine when the user chose another one, and whether to allow the same run from now on\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.ApproveJobAsync(DiGi.User.WebAPI.UI.Classes.UserNodeApprovalParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the job after the answer, 400 without an identifier, or the status the answer was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.ApprovePairingAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodesController\.ApprovePairingAsync\(JsonObject, CancellationToken\) Method

Approves a pairing for the signed\-in user's account and creates the machine \(04 §2\), optionally taking the place of one of the account's machines \(D118\)\.

The body is forwarded as the page sent it - the upstream's `NodePairingApproveRequest` members (`UserCode`, `Name`, `ReplaceNodeId`) - and the upstream keeps only those it knows.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ApprovePairingAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.ApprovePairingAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body: the user code and, optionally, the display name and the machine to replace\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.ApprovePairingAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the new machine's identifier, or the status the approval was refused with \(403 when the session is not fresh, 409 at the machine limit, 429 in a lockout\)\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.ApproveWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeApprovalParameter,System.Threading.CancellationToken)'></a>

## NodesController\.ApproveWorkflowAsync\(UserNodeApprovalParameter, CancellationToken\) Method

Runs a workflow of an AI model that waits for the user's answer \(19 §5\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ApproveWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeApprovalParameter? userNodeApprovalParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.ApproveWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeApprovalParameter,System.Threading.CancellationToken).userNodeApprovalParameter'></a>

`userNodeApprovalParameter` [UserNodeApprovalParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeApprovalParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeApprovalParameter')

The waiting workflow, the machine when the user chose another one, and whether to allow the same run from now on\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.ApproveWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeApprovalParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the workflow after the answer, 400 without an identifier, or the status the answer was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.CancelJobAsync(DiGi.User.WebAPI.UI.Classes.UserNodeJobCancelParameter,System.Threading.CancellationToken)'></a>

## NodesController\.CancelJobAsync\(UserNodeJobCancelParameter, CancellationToken\) Method

Cancels one of the signed\-in user's jobs: a queued or interrupted one ends at once, one a machine works on is asked to stop \(04 §6\)\.

The identifier travels in the upstream path; the relayed body is the empty JSON object the upstream route checks the content type of.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> CancelJobAsync(DiGi.User.WebAPI.UI.Classes.UserNodeJobCancelParameter? userNodeJobCancelParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.CancelJobAsync(DiGi.User.WebAPI.UI.Classes.UserNodeJobCancelParameter,System.Threading.CancellationToken).userNodeJobCancelParameter'></a>

`userNodeJobCancelParameter` [UserNodeJobCancelParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeJobCancelParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeJobCancelParameter')

The identifier of the job to cancel\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.CancelJobAsync(DiGi.User.WebAPI.UI.Classes.UserNodeJobCancelParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the job's state, 400 without an identifier, 409 for a job that has ended, or the status the change was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.CancelWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowCancelParameter,System.Threading.CancellationToken)'></a>

## NodesController\.CancelWorkflowAsync\(UserNodeWorkflowCancelParameter, CancellationToken\) Method

Cancels one of the signed\-in user's workflows \(18 §5\.5\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> CancelWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowCancelParameter? userNodeWorkflowCancelParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.CancelWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowCancelParameter,System.Threading.CancellationToken).userNodeWorkflowCancelParameter'></a>

`userNodeWorkflowCancelParameter` [UserNodeWorkflowCancelParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowCancelParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeWorkflowCancelParameter')

The identifier of the workflow\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.CancelWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowCancelParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the workflow's state, 400 without an identifier, 409 for a workflow that has ended, or the status the change was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.CancelWorkflowSeriesAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter,System.Threading.CancellationToken)'></a>

## NodesController\.CancelWorkflowSeriesAsync\(UserNodeWorkflowSeriesParameter, CancellationToken\) Method

Cancels the signed\-in user's repeated runs with the current one \(18 §5\.6\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> CancelWorkflowSeriesAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter? userNodeWorkflowSeriesParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.CancelWorkflowSeriesAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter,System.Threading.CancellationToken).userNodeWorkflowSeriesParameter'></a>

`userNodeWorkflowSeriesParameter` [UserNodeWorkflowSeriesParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeWorkflowSeriesParameter')

The identifier of the repeated runs\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.CancelWorkflowSeriesAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding their state, 400 without an identifier, 409 when they have ended, or the status the change was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.ClearDisputeAsync(DiGi.User.WebAPI.UI.Classes.UserNodeDisputeClearParameter,System.Threading.CancellationToken)'></a>

## NodesController\.ClearDisputeAsync\(UserNodeDisputeClearParameter, CancellationToken\) Method

Clears the dispute mark of a machine of the signed\-in user \(07 §6\): the machine is chosen again by "any of my machines" and "any machine I can use"\.

The upstream answers 403 for a password sign-in that is too old, 404 for a machine the account does not own and 409 for a mark only the operator can clear; each is passed on for the page to explain.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ClearDisputeAsync(DiGi.User.WebAPI.UI.Classes.UserNodeDisputeClearParameter? userNodeDisputeClearParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.ClearDisputeAsync(DiGi.User.WebAPI.UI.Classes.UserNodeDisputeClearParameter,System.Threading.CancellationToken).userNodeDisputeClearParameter'></a>

`userNodeDisputeClearParameter` [UserNodeDisputeClearParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeDisputeClearParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeDisputeClearParameter')

The identifier of the machine\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.ClearDisputeAsync(DiGi.User.WebAPI.UI.Classes.UserNodeDisputeClearParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') confirming the change, 400 without an identifier, or the status the change was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.CreateJobAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodesController\.CreateJobAsync\(JsonObject, CancellationToken\) Method

Runs a script: creates a queued job on one of the signed\-in user's machines \(04 §6\)\.

The body is forwarded as the page sent it - the upstream's `NodeJobCreateRequest` members (`PackageId`, `Target`, `NodeId`, `InputJson`, `RequestId`) - and the upstream keeps only those it knows. A repeated `RequestId` answers the job it already created, so a click lost on a slow link never runs twice.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> CreateJobAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.CreateJobAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body: the script, the machine selection, the input JSON as text and the request identifier\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.CreateJobAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the new job, or the status the run was refused with \(409 for a disabled script, 413 over the input limit, 429 at the account's job limit\)\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.CreateSetupAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodesController\.CreateSetupAsync\(JsonObject, CancellationToken\) Method

Saves a setup under a new name \(25 §6\)\.

The body is forwarded as the page sent it - the upstream's `NodeRunSetupRequest` members (`Name`, one of `JobId`, `WorkflowId`, `PackageId` or `Workflow` with `Version`, `ParametersJson`, `Target`, `NodeId`).

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> CreateSetupAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.CreateSetupAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body: the name and what the setup runs\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.CreateSetupAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the setup, or the status it was refused with \(409 for a name already used or too many setups\)\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.CreateWorkflowAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodesController\.CreateWorkflowAsync\(JsonObject, CancellationToken\) Method

Starts a workflow \(18 §5\)\.

The body is forwarded as the page sent it - the upstream's `NodeWorkflowCreateRequest` members (`Name`, `Version`, `ParametersJson`, `Target`, `NodeId`, `RequestId`, `Repeat`) - and the upstream keeps only those it knows. A repeated `RequestId` answers the workflow it already started.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> CreateWorkflowAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.CreateWorkflowAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body: the workflow, its parameters as text, the machine selection and the request identifier\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.CreateWorkflowAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the workflow's state, or the status the start was refused with \(409 for a request identifier used with other parameters, 429 at the limit of active workflows\)\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.DenyJobAsync(DiGi.User.WebAPI.UI.Classes.UserNodeDenialParameter,System.Threading.CancellationToken)'></a>

## NodesController\.DenyJobAsync\(UserNodeDenialParameter, CancellationToken\) Method

Denies a job of an AI model that waits for the user's answer \(19 §5\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> DenyJobAsync(DiGi.User.WebAPI.UI.Classes.UserNodeDenialParameter? userNodeDenialParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.DenyJobAsync(DiGi.User.WebAPI.UI.Classes.UserNodeDenialParameter,System.Threading.CancellationToken).userNodeDenialParameter'></a>

`userNodeDenialParameter` [UserNodeDenialParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeDenialParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeDenialParameter')

The waiting job\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.DenyJobAsync(DiGi.User.WebAPI.UI.Classes.UserNodeDenialParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the job after the answer, 400 without an identifier, or the status the answer was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.DenyWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeDenialParameter,System.Threading.CancellationToken)'></a>

## NodesController\.DenyWorkflowAsync\(UserNodeDenialParameter, CancellationToken\) Method

Denies a workflow of an AI model that waits for the user's answer \(19 §5\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> DenyWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeDenialParameter? userNodeDenialParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.DenyWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeDenialParameter,System.Threading.CancellationToken).userNodeDenialParameter'></a>

`userNodeDenialParameter` [UserNodeDenialParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeDenialParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeDenialParameter')

The waiting workflow\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.DenyWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeDenialParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the workflow after the answer, 400 without an identifier, or the status the answer was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.EstimateAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodesController\.EstimateAsync\(JsonObject, CancellationToken\) Method

Says what a run would need before it is started: the amount of work, a time range and the data to move \(25 §3\.2\)\. Nothing is created\.

The body is forwarded as the page sent it - the upstream's `NodeEstimateRequest` members (`PackageId` or `Workflow` with `Version`, `ParametersJson`, `Target`, `NodeId`).

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> EstimateAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.EstimateAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body: what would run, its parameters and the machine selection\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.EstimateAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the estimate, or the status it was refused with \(429 over the estimates of an hour\)\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetAiPermissionsAsync(System.Threading.CancellationToken)'></a>

## NodesController\.GetAiPermissionsAsync\(CancellationToken\) Method

Reads what AI models may do with the signed\-in user's machines \(19 §6\): the pause switch, the jobs they have queued and running, and the permissions of the Assistant and of every `node.run` token\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetAiPermissionsAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetAiPermissionsAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the permissions, or the status the read was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetArtifactAsync(string,string,System.Threading.CancellationToken)'></a>

## NodesController\.GetArtifactAsync\(string, string, CancellationToken\) Method

Downloads an artifact of the signed\-in user \(18 §4\)\.

The file is passed on as it arrives, never held in memory, and always as an attachment with `X-Content-Type-Options: nosniff`, so a result a machine made is saved and never runs as a page of the site. Only the file name is taken from the upstream's headers, unless the page names the file: a list of objects has no name of its own, and the save window then shows the name the list of result files does.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetArtifactAsync(string? sha256, string? name=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetArtifactAsync(string,string,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The identifier of the artifact: 64 hexadecimal digits\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetArtifactAsync(string,string,System.Threading.CancellationToken).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name to save the file under, without the `.gz` it always gets; left out, the upstream's\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetArtifactAsync(string,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the file, 400 for another identifier or a name that is no file name, or the status the download was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetAsync(System.Threading.CancellationToken)'></a>

## NodesController\.GetAsync\(CancellationToken\) Method

Lists the signed\-in user's machines with their specification, live load and default flag \(04 §2\.3, D58, D108\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the machine overviews, or the status the read was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetCountiesAsync(string,System.Threading.CancellationToken)'></a>

## NodesController\.GetCountiesAsync\(string, CancellationToken\) Method

Searches the administrative areas by name for the county picker of the run form \(the `digi-county-id` parameters of a script\)\. The answer is the GIS service's, unfiltered: every area type, each county part with its own identifier; the page keeps the counties and takes all parts of the one chosen\.

The service's route is anonymous, so no session token is sent to it; the session is still asked for, so this host is not an open proxy.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetCountiesAsync(string? text, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetCountiesAsync(string,System.Threading.CancellationToken).text'></a>

`text` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

A part of the name\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetCountiesAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the matching areas, 401 without a session, 400 without a text, or the status the search was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetCountiesByIdsAsync(int[],System.Threading.CancellationToken)'></a>

## NodesController\.GetCountiesByIdsAsync\(int\[\], CancellationToken\) Method

Names the counties of a run by their identifiers, for its parameters in the details \(10 §2\.3\)\.

The service's route is anonymous, so no session token is sent to it; the session is still asked for, so this host is not an open proxy.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetCountiesByIdsAsync(int[]? ids, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetCountiesByIdsAsync(int[],System.Threading.CancellationToken).ids'></a>

`ids` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The identifiers, at most 200\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetCountiesByIdsAsync(int[],System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the areas, 401 without a session, 400 without an identifier or with too many, or the status the read was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetDownloadAsync(System.Threading.CancellationToken)'></a>

## NodesController\.GetDownloadAsync\(CancellationToken\) Method

Sends the browser to the current DiGi Node installer \(10 §7\)\.

A 302 rather than a proxied download: the file is served from the `node/releases` folder of the API host as an attachment with `X-Content-Type-Options: nosniff`, so a downloaded artifact never runs as a page of the site. Nothing is asked of the upstream and nothing changes - a GET that only redirects.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetDownloadAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetDownloadAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') that is a 302 redirect to [NodeDownloadUri](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.Default.NodeDownloadUri 'DiGi\.User\.WebAPI\.UI\.Constants\.Default\.NodeDownloadUri')\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetEventsAsync(System.Nullable_long_,System.Nullable_int_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,System.Nullable_bool_,System.Threading.CancellationToken)'></a>

## NodesController\.GetEventsAsync\(Nullable\<long\>, Nullable\<int\>, Nullable\<Guid\>, Nullable\<Guid\>, string, string, Nullable\<bool\>, CancellationToken\) Method

Lists the signed\-in user's events, newest first, with the cursors to ask for the newer and the older ones \(04 §6\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetEventsAsync(System.Nullable<long> after, System.Nullable<int> take, System.Nullable<System.Guid> nodeId, System.Nullable<System.Guid> jobId, string? category, string? before, System.Nullable<bool> isRead, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetEventsAsync(System.Nullable_long_,System.Nullable_int_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,System.Nullable_bool_,System.Threading.CancellationToken).after'></a>

`after` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The serial of an event \- the microseconds since the epoch of its time \- to list only the ones after it\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetEventsAsync(System.Nullable_long_,System.Nullable_int_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,System.Nullable_bool_,System.Threading.CancellationToken).take'></a>

`take` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How many at most; 50 by default, never over 200\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetEventsAsync(System.Nullable_long_,System.Nullable_int_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,System.Nullable_bool_,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

A machine, to list only the events about it\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetEventsAsync(System.Nullable_long_,System.Nullable_int_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,System.Nullable_bool_,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

A job, to list only the events about it\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetEventsAsync(System.Nullable_long_,System.Nullable_int_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,System.Nullable_bool_,System.Threading.CancellationToken).category'></a>

`category` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

A `NodeEventCategory` by name or number, to list only the events in it \(17 §6\)\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetEventsAsync(System.Nullable_long_,System.Nullable_int_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,System.Nullable_bool_,System.Threading.CancellationToken).before'></a>

`before` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The `OlderCursor` of a page, to list the page of older events that follows it, under the same filters\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetEventsAsync(System.Nullable_long_,System.Nullable_int_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,System.Nullable_bool_,System.Threading.CancellationToken).isRead'></a>

`isRead` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

True to list only the events marked as read, false only the unread ones, or nothing for both\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetEventsAsync(System.Nullable_long_,System.Nullable_int_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,System.Nullable_bool_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the events, or the status the read was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetEventsSummaryAsync(System.Threading.CancellationToken)'></a>

## NodesController\.GetEventsSummaryAsync\(CancellationToken\) Method

Gives what the bell of the page shows: how many events wait, whether a decision or a security event is among them, and whether the page should keep asking \(04 §6, D62\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetEventsSummaryAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetEventsSummaryAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the counts, or the status the read was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetFitAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken)'></a>

## NodesController\.GetFitAsync\(Nullable\<Guid\>, CancellationToken\) Method

For one machine, every script the signed\-in user can run with a verdict whether it fits \(04 §6\): the machine's "Can run" list\.

The verdicts are the server's (D63): the page shows them and never computes one of its own.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetFitAsync(System.Nullable<System.Guid> nodeId, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetFitAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetFitAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the per\-script fits, 400 without an identifier, 404 for a machine the caller has no grant on, or the status the read was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetJobAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken)'></a>

## NodesController\.GetJobAsync\(Nullable\<Guid\>, CancellationToken\) Method

Reads one of the signed\-in user's jobs with its last log lines and its result \(04 §6\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetJobAsync(System.Nullable<System.Guid> id, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetJobAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken).id'></a>

`id` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The job\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetJobAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the job, 400 without an identifier, 404 for a job that is not the caller's, or the status the read was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetJobsAsync(System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,System.Threading.CancellationToken)'></a>

## NodesController\.GetJobsAsync\(Nullable\<int\>, Nullable\<int\>, Nullable\<bool\>, CancellationToken\) Method

Lists the signed\-in user's jobs, newest first, with their progress \(04 §6\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetJobsAsync(System.Nullable<int> state, System.Nullable<int> take, System.Nullable<bool> standalone, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetJobsAsync(System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,System.Threading.CancellationToken).state'></a>

`state` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

A `NodeJobStatus` as its integer, to list only the jobs in it, or nothing for all\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetJobsAsync(System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,System.Threading.CancellationToken).take'></a>

`take` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How many at most; 50 by default, never over 200\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetJobsAsync(System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,System.Threading.CancellationToken).standalone'></a>

`standalone` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

True to list only the jobs that belong to no workflow\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetJobsAsync(System.Nullable_int_,System.Nullable_int_,System.Nullable_bool_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the jobs, or the status the read was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetNotificationsAsync(System.Threading.CancellationToken)'></a>

## NodesController\.GetNotificationsAsync\(CancellationToken\) Method

Reads the notification preferences of the signed\-in user as a whole \(17 §6\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetNotificationsAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetNotificationsAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the preferences, or the status the read was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetPackageFitAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken)'></a>

## NodesController\.GetPackageFitAsync\(Nullable\<Guid\>, CancellationToken\) Method

For one script, every machine the signed\-in user can use with a fit verdict and its reasons, in the server's ranking \(10 §4\.1\): a machine that does not fit comes last\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetPackageFitAsync(System.Nullable<System.Guid> packageId, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetPackageFitAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken).packageId'></a>

`packageId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The script\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetPackageFitAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the per\-machine fits, 400 without an identifier, 404 for a script the caller cannot run, or the status the read was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetPackagesAsync(System.Threading.CancellationToken)'></a>

## NodesController\.GetPackagesAsync\(CancellationToken\) Method

Lists the scripts the signed\-in user can run, with their parameter schema and requirements \(06 §5\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetPackagesAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetPackagesAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the packages, or the status the read was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetPairingAsync(string,System.Threading.CancellationToken)'></a>

## NodesController\.GetPairingAsync\(string, CancellationToken\) Method

Shows the waiting pairing behind a user code: the machine name, the operating system and the country of the requesting address \(04 §2\.1\)\.

The page asks with `code`; the upstream calls it `userCode`, so the parameter is renamed here - keep both names in step when either changes.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetPairingAsync(string? code, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetPairingAsync(string,System.Threading.CancellationToken).code'></a>

`code` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The code shown in the tray, with or without its display hyphen\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetPairingAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the pairing details, or the status the lookup was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetReleaseAsync(System.Threading.CancellationToken)'></a>

## NodesController\.GetReleaseAsync\(CancellationToken\) Method

Describes the current DiGi Node installer: version, date, size and SHA\-256 of `Setup.exe` \(10 §7\)\.

Anonymous, as the upstream is: the download page reads it before anybody signs in, so no session token is presented, whether or not the visitor has one.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetReleaseAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetReleaseAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the release description, 404 when nothing is published, or the status the read was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetResultsOverviewAsync(string,System.Nullable_int_,string,string,System.Threading.CancellationToken)'></a>

## NodesController\.GetResultsOverviewAsync\(string, Nullable\<int\>, string, string, CancellationToken\) Method

Says how the stored results of one county part compare with what a run would calculate them from today \(25 §4\.3\)\.

The service makes the comparison as a server step: until it is made the answer is 202, and the same request asks again. It is kept for an hour.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetResultsOverviewAsync(string? workflow, System.Nullable<int> countyId, string? parameters, string? version, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetResultsOverviewAsync(string,System.Nullable_int_,string,string,System.Threading.CancellationToken).workflow'></a>

`workflow` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The workflow whose parameters say what a run calculates\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetResultsOverviewAsync(string,System.Nullable_int_,string,string,System.Threading.CancellationToken).countyId'></a>

`countyId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The county part\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetResultsOverviewAsync(string,System.Nullable_int_,string,string,System.Threading.CancellationToken).parameters'></a>

`parameters` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The parameters of a run without its county parts, as JSON\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetResultsOverviewAsync(string,System.Nullable_int_,string,string,System.Threading.CancellationToken).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the workflow; left out, the newest\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetResultsOverviewAsync(string,System.Nullable_int_,string,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the counts, 202 while the comparison waits, or the status the read was refused with \(429 when too many steps of the account wait\)\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetSettingsAsync(System.Threading.CancellationToken)'></a>

## NodesController\.GetSettingsAsync\(CancellationToken\) Method

Reads the effective settings of the signed\-in user: the values, the sources, the ranges and the current use \(24 §6\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetSettingsAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetSettingsAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the settings, or the status the read was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetSetupsAsync(System.Threading.CancellationToken)'></a>

## NodesController\.GetSetupsAsync\(CancellationToken\) Method

Lists the signed\-in user's saved setups, each with the version a run would take, what differs from the last time and the last run \(25 §6\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetSetupsAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetSetupsAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the setups, or the status the read was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetWorkflowAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken)'></a>

## NodesController\.GetWorkflowAsync\(Nullable\<Guid\>, CancellationToken\) Method

Reads one of the signed\-in user's workflows with its steps and results \(18 §5\.5\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetWorkflowAsync(System.Nullable<System.Guid> id, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetWorkflowAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken).id'></a>

`id` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The workflow\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetWorkflowAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the workflow, 400 without an identifier, 404 for a workflow that is not the caller's, or the status the read was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetWorkflowDefinitionsAsync(System.Threading.CancellationToken)'></a>

## NodesController\.GetWorkflowDefinitionsAsync\(CancellationToken\) Method

Lists the workflows the signed\-in user may start, each with its parameter schema and steps \(18 §5\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetWorkflowDefinitionsAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetWorkflowDefinitionsAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the definitions, or the status the read was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetWorkflowMapAsync(System.Nullable_System.Guid_,string,System.Nullable_long_,System.Threading.CancellationToken)'></a>

## NodesController\.GetWorkflowMapAsync\(Nullable\<Guid\>, string, Nullable\<long\>, CancellationToken\) Method

Reads the map values of one of the signed\-in user's workflows: those of the tiles finished since the last answer, with their states \(25 §5 and §9\.2\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetWorkflowMapAsync(System.Nullable<System.Guid> id, string? value, System.Nullable<long> after, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetWorkflowMapAsync(System.Nullable_System.Guid_,string,System.Nullable_long_,System.Threading.CancellationToken).id'></a>

`id` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The workflow\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetWorkflowMapAsync(System.Nullable_System.Guid_,string,System.Nullable_long_,System.Threading.CancellationToken).value'></a>

`value` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The value to read, as the answer's declarations name it\. Left out, the service chooses\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetWorkflowMapAsync(System.Nullable_System.Guid_,string,System.Nullable_long_,System.Threading.CancellationToken).after'></a>

`after` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The `After` of the last answer; left out, the values are read from the start\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetWorkflowMapAsync(System.Nullable_System.Guid_,string,System.Nullable_long_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the values, 400 without an identifier, 404 for a workflow that is not the caller's, or the status the read was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetWorkflowResultsAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken)'></a>

## NodesController\.GetWorkflowResultsAsync\(Nullable\<Guid\>, CancellationToken\) Method

Downloads every result file of one of the signed\-in user's workflows as a single zip \(10 §2\.3\)\.

The files are read from the service one after another and written into the answer as they arrive, unpacked from their gzip, so neither memory nor the disk of this host holds them. A file whose time has passed is left out; one that the service no longer has is named in `not-included.txt`. Any other failure breaks the connection off, so the browser reports a failed download instead of keeping an incomplete zip.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetWorkflowResultsAsync(System.Nullable<System.Guid> id, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetWorkflowResultsAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken).id'></a>

`id` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The workflow\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetWorkflowResultsAsync(System.Nullable_System.Guid_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') once the zip is written, 400 without an identifier, 404 for a workflow without a file to download, or the status the read was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetWorkflowsAsync(System.Nullable_int_,System.Nullable_int_,System.Threading.CancellationToken)'></a>

## NodesController\.GetWorkflowsAsync\(Nullable\<int\>, Nullable\<int\>, CancellationToken\) Method

Lists the signed\-in user's workflows, newest first \(18 §5\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetWorkflowsAsync(System.Nullable<int> state, System.Nullable<int> take, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetWorkflowsAsync(System.Nullable_int_,System.Nullable_int_,System.Threading.CancellationToken).state'></a>

`state` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

A `NodeWorkflowStatus` as its integer, to list only the workflows in it, or nothing for all\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetWorkflowsAsync(System.Nullable_int_,System.Nullable_int_,System.Threading.CancellationToken).take'></a>

`take` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How many at most; 50 by default, never over 200\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetWorkflowsAsync(System.Nullable_int_,System.Nullable_int_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the workflows, or the status the read was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetWorkflowSeriesAsync(System.Nullable_int_,System.Threading.CancellationToken)'></a>

## NodesController\.GetWorkflowSeriesAsync\(Nullable\<int\>, CancellationToken\) Method

Lists the signed\-in user's repeated runs, those that go on first \(18 §5\.6\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetWorkflowSeriesAsync(System.Nullable<int> take, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetWorkflowSeriesAsync(System.Nullable_int_,System.Threading.CancellationToken).take'></a>

`take` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How many at most; 20 by default, never over 100\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.GetWorkflowSeriesAsync(System.Nullable_int_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the repeated runs, or the status the read was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.PauseAiAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodesController\.PauseAiAsync\(JsonObject, CancellationToken\) Method

Pauses or resumes all AI models of the account \(19 §3\)\. The body is forwarded as the page sent it \- the upstream's `NodeAiPauseRequest` members \(`Paused`, `CancelJobs`\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> PauseAiAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.PauseAiAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body: whether to pause, and whether to cancel the jobs AI models have queued and running\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.PauseAiAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the permissions after the change, or the status it was refused with \(403 when resuming and the session is not fresh\)\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.PauseWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowPauseParameter,System.Threading.CancellationToken)'></a>

## NodesController\.PauseWorkflowAsync\(UserNodeWorkflowPauseParameter, CancellationToken\) Method

Pauses one of the signed\-in user's running workflows: what runs ends normally and nothing more is handed out \(18 §5\.5\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> PauseWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowPauseParameter? userNodeWorkflowPauseParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.PauseWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowPauseParameter,System.Threading.CancellationToken).userNodeWorkflowPauseParameter'></a>

`userNodeWorkflowPauseParameter` [UserNodeWorkflowPauseParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowPauseParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeWorkflowPauseParameter')

The identifier of the workflow\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.PauseWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowPauseParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the workflow's state, 400 without an identifier, 409 for a workflow that does not run, or the status the change was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.PauseWorkflowSeriesAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter,System.Threading.CancellationToken)'></a>

## NodesController\.PauseWorkflowSeriesAsync\(UserNodeWorkflowSeriesParameter, CancellationToken\) Method

Pauses the signed\-in user's repeated runs: the current run is paused and no further one starts \(18 §5\.6\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> PauseWorkflowSeriesAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter? userNodeWorkflowSeriesParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.PauseWorkflowSeriesAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter,System.Threading.CancellationToken).userNodeWorkflowSeriesParameter'></a>

`userNodeWorkflowSeriesParameter` [UserNodeWorkflowSeriesParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeWorkflowSeriesParameter')

The identifier of the repeated runs\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.PauseWorkflowSeriesAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding their state, 400 without an identifier, 409 when they have ended, or the status the change was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.PinArtifactAsync(DiGi.User.WebAPI.UI.Classes.UserNodeArtifactPinParameter,System.Threading.CancellationToken)'></a>

## NodesController\.PinArtifactAsync\(UserNodeArtifactPinParameter, CancellationToken\) Method

Keeps an artifact of the signed\-in user beyond its retention, or releases it \(18 §4\.3\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> PinArtifactAsync(DiGi.User.WebAPI.UI.Classes.UserNodeArtifactPinParameter? userNodeArtifactPinParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.PinArtifactAsync(DiGi.User.WebAPI.UI.Classes.UserNodeArtifactPinParameter,System.Threading.CancellationToken).userNodeArtifactPinParameter'></a>

`userNodeArtifactPinParameter` [UserNodeArtifactPinParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeArtifactPinParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeArtifactPinParameter')

The identifier of the artifact and the answer whether it is kept\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.PinArtifactAsync(DiGi.User.WebAPI.UI.Classes.UserNodeArtifactPinParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') confirming the change, 400 without an identifier or an answer, or the status the change was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.ReadEventsAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodesController\.ReadEventsAsync\(JsonObject, CancellationToken\) Method

Marks events of the signed\-in user as read \(04 §6\): by their ids, or every one created up to a time\.

The body is forwarded as the page sent it - the upstream's `NodeEventReadRequest` members (`Ids`, `UpTo`) - and the upstream keeps only those it knows.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ReadEventsAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.ReadEventsAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body: the event ids, or the time up to which every event is marked read\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.ReadEventsAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') confirming the change, or the status it was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.RemoveAsync(DiGi.User.WebAPI.UI.Classes.UserNodeRemoveParameter,System.Threading.CancellationToken)'></a>

## NodesController\.RemoveAsync\(UserNodeRemoveParameter, CancellationToken\) Method

Removes a machine of the signed\-in user \(04 §2\.3\): the upstream revokes it, ends its grants and cancels the jobs that name it\.

A JSON POST rather than a DELETE, like every write this relay accepts, so the JSON content-type check guards it too (the upstream verb is a DELETE with `id` in its query).

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> RemoveAsync(DiGi.User.WebAPI.UI.Classes.UserNodeRemoveParameter? userNodeRemoveParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.RemoveAsync(DiGi.User.WebAPI.UI.Classes.UserNodeRemoveParameter,System.Threading.CancellationToken).userNodeRemoveParameter'></a>

`userNodeRemoveParameter` [UserNodeRemoveParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeRemoveParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeRemoveParameter')

The identifier of the machine to remove\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.RemoveAsync(DiGi.User.WebAPI.UI.Classes.UserNodeRemoveParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') confirming the removal, 400 without an identifier, or the status the change was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.RemoveJobAsync(DiGi.User.WebAPI.UI.Classes.UserNodeRunRemoveParameter,System.Threading.CancellationToken)'></a>

## NodesController\.RemoveJobAsync\(UserNodeRunRemoveParameter, CancellationToken\) Method

Deletes one of the signed\-in user's ended jobs with its log, its result and its files \(05 §5\)\. It cannot be undone\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> RemoveJobAsync(DiGi.User.WebAPI.UI.Classes.UserNodeRunRemoveParameter? userNodeRunRemoveParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.RemoveJobAsync(DiGi.User.WebAPI.UI.Classes.UserNodeRunRemoveParameter,System.Threading.CancellationToken).userNodeRunRemoveParameter'></a>

`userNodeRunRemoveParameter` [UserNodeRunRemoveParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeRunRemoveParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeRunRemoveParameter')

The identifier of the job\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.RemoveJobAsync(DiGi.User.WebAPI.UI.Classes.UserNodeRunRemoveParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') with 200, 400 without an identifier, or the status the removal was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.RemoveSetupAsync(DiGi.User.WebAPI.UI.Classes.UserNodeSetupRemoveParameter,System.Threading.CancellationToken)'></a>

## NodesController\.RemoveSetupAsync\(UserNodeSetupRemoveParameter, CancellationToken\) Method

Deletes one of the signed\-in user's setups\. Runs started from it stay \(25 §6\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> RemoveSetupAsync(DiGi.User.WebAPI.UI.Classes.UserNodeSetupRemoveParameter? userNodeSetupRemoveParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.RemoveSetupAsync(DiGi.User.WebAPI.UI.Classes.UserNodeSetupRemoveParameter,System.Threading.CancellationToken).userNodeSetupRemoveParameter'></a>

`userNodeSetupRemoveParameter` [UserNodeSetupRemoveParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeSetupRemoveParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeSetupRemoveParameter')

The identifier of the setup\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.RemoveSetupAsync(DiGi.User.WebAPI.UI.Classes.UserNodeSetupRemoveParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') with 200, 400 without an identifier, or the status the removal was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.RemoveWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeRunRemoveParameter,System.Threading.CancellationToken)'></a>

## NodesController\.RemoveWorkflowAsync\(UserNodeRunRemoveParameter, CancellationToken\) Method

Deletes one of the signed\-in user's ended workflows with its jobs, logs, results and files \(05 §5\)\. It cannot be undone\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> RemoveWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeRunRemoveParameter? userNodeRunRemoveParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.RemoveWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeRunRemoveParameter,System.Threading.CancellationToken).userNodeRunRemoveParameter'></a>

`userNodeRunRemoveParameter` [UserNodeRunRemoveParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeRunRemoveParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeRunRemoveParameter')

The identifier of the workflow\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.RemoveWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeRunRemoveParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') with 200, 400 without an identifier, or the status the removal was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.RemoveWorkflowSeriesAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter,System.Threading.CancellationToken)'></a>

## NodesController\.RemoveWorkflowSeriesAsync\(UserNodeWorkflowSeriesParameter, CancellationToken\) Method

Takes the signed\-in user's ended repeated runs off the list; their runs stay \(18 §5\.6\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> RemoveWorkflowSeriesAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter? userNodeWorkflowSeriesParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.RemoveWorkflowSeriesAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter,System.Threading.CancellationToken).userNodeWorkflowSeriesParameter'></a>

`userNodeWorkflowSeriesParameter` [UserNodeWorkflowSeriesParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeWorkflowSeriesParameter')

The identifier of the repeated runs\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.RemoveWorkflowSeriesAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding an empty object, 400 without an identifier, 409 while they go on, or the status the change was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.RerunJobAsync(DiGi.User.WebAPI.UI.Classes.UserNodeJobRerunParameter,System.Threading.CancellationToken)'></a>

## NodesController\.RerunJobAsync\(UserNodeJobRerunParameter, CancellationToken\) Method

Runs an expired, failed or cancelled job of the signed\-in user again with the same input, continuing from its checkpoint \(04 §6, D102\)\.

The identifier travels in the upstream path; `PackageId` and `RequestId` are relayed as the members of the upstream's `NodeJobRerunRequest`, each omitted when the page did not send it.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> RerunJobAsync(DiGi.User.WebAPI.UI.Classes.UserNodeJobRerunParameter? userNodeJobRerunParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.RerunJobAsync(DiGi.User.WebAPI.UI.Classes.UserNodeJobRerunParameter,System.Threading.CancellationToken).userNodeJobRerunParameter'></a>

`userNodeJobRerunParameter` [UserNodeJobRerunParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeJobRerunParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeJobRerunParameter')

The identifier of the job and the optional package version and request identifier\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.RerunJobAsync(DiGi.User.WebAPI.UI.Classes.UserNodeJobRerunParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the new job, 400 without an identifier, 409 for a job that has not ended or a disabled script, or the status the run was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.ResumeWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowPauseParameter,System.Threading.CancellationToken)'></a>

## NodesController\.ResumeWorkflowAsync\(UserNodeWorkflowPauseParameter, CancellationToken\) Method

Lets one of the signed\-in user's paused workflows go on \(18 §5\.5\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ResumeWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowPauseParameter? userNodeWorkflowPauseParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.ResumeWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowPauseParameter,System.Threading.CancellationToken).userNodeWorkflowPauseParameter'></a>

`userNodeWorkflowPauseParameter` [UserNodeWorkflowPauseParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowPauseParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeWorkflowPauseParameter')

The identifier of the workflow\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.ResumeWorkflowAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowPauseParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the workflow's state, 400 without an identifier, 409 for a workflow that does not run, or the status the change was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.ResumeWorkflowSeriesAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter,System.Threading.CancellationToken)'></a>

## NodesController\.ResumeWorkflowSeriesAsync\(UserNodeWorkflowSeriesParameter, CancellationToken\) Method

Lets the signed\-in user's paused repeated runs go on \(18 §5\.6\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ResumeWorkflowSeriesAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter? userNodeWorkflowSeriesParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.ResumeWorkflowSeriesAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter,System.Threading.CancellationToken).userNodeWorkflowSeriesParameter'></a>

`userNodeWorkflowSeriesParameter` [UserNodeWorkflowSeriesParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeWorkflowSeriesParameter')

The identifier of the repeated runs\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.ResumeWorkflowSeriesAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding their state, 400 without an identifier, 409 when they have ended, or the status the change was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.SetAiPermissionsAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodesController\.SetAiPermissionsAsync\(JsonObject, CancellationToken\) Method

Saves the AI permissions of the Assistant or of one token \(19 §4\)\. The body is forwarded as the page sent it \- the upstream's `NodeAiPermissionRequest` members \(`Subject`, `AccessTokenId`, `Settings`, `CancelJobs`\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> SetAiPermissionsAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.SetAiPermissionsAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body: the subject and its new settings\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.SetAiPermissionsAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the permissions after the change, or the status it was refused with \(403 when a change allows more and the session is not fresh\)\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.SetDefaultAsync(DiGi.User.WebAPI.UI.Classes.UserNodeDefaultParameter,System.Threading.CancellationToken)'></a>

## NodesController\.SetDefaultAsync\(UserNodeDefaultParameter, CancellationToken\) Method

Makes a machine the default machine of the signed\-in user's account, or stops \(D58\): the default machine comes first when a job that names no machine is given out\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> SetDefaultAsync(DiGi.User.WebAPI.UI.Classes.UserNodeDefaultParameter? userNodeDefaultParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.SetDefaultAsync(DiGi.User.WebAPI.UI.Classes.UserNodeDefaultParameter,System.Threading.CancellationToken).userNodeDefaultParameter'></a>

`userNodeDefaultParameter` [UserNodeDefaultParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeDefaultParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeDefaultParameter')

The identifier of the machine and the answer whether it is to be the default\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.SetDefaultAsync(DiGi.User.WebAPI.UI.Classes.UserNodeDefaultParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') confirming the change, 400 for a body without an identifier or answer, or the status the change was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.SetMachineSettingsAsync(DiGi.User.WebAPI.UI.Classes.UserNodeMachineSettingsParameter,System.Threading.CancellationToken)'></a>

## NodesController\.SetMachineSettingsAsync\(UserNodeMachineSettingsParameter, CancellationToken\) Method

Renames a machine of the signed\-in user or changes its processor and memory limits \(DiGi\.Node D179\)\. The machine applies the change with its next heartbeat; until then the machine list shows it as waiting\.

The upstream answers 400 for a value it refuses and 404 for a machine the account does not own; both are passed on.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> SetMachineSettingsAsync(DiGi.User.WebAPI.UI.Classes.UserNodeMachineSettingsParameter? userNodeMachineSettingsParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.SetMachineSettingsAsync(DiGi.User.WebAPI.UI.Classes.UserNodeMachineSettingsParameter,System.Threading.CancellationToken).userNodeMachineSettingsParameter'></a>

`userNodeMachineSettingsParameter` [UserNodeMachineSettingsParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeMachineSettingsParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeMachineSettingsParameter')

The identifier of the machine and the values to change\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.SetMachineSettingsAsync(DiGi.User.WebAPI.UI.Classes.UserNodeMachineSettingsParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') confirming the change, 400 without an identifier or a value, or the status the change was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.SetNotificationsAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodesController\.SetNotificationsAsync\(JsonObject, CancellationToken\) Method

Writes the notification preferences of the signed\-in user as a whole \(17 §6\)\.

The body is forwarded as the page sent it - the upstream's `NodeNotificationPreferenceSet` - and the upstream keeps only the members its contract declares. Security cannot be muted; the upstream refuses a body that tries.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> SetNotificationsAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.SetNotificationsAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body: the preferences by category\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.SetNotificationsAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') confirming the change, or the status it was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.SetSettingsAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodesController\.SetSettingsAsync\(JsonObject, CancellationToken\) Method

Sets one setting of the signed\-in user \(24 §6\)\.

The body is forwarded as the page sent it - the upstream's `NodeUserSettingRequest` members (`Key`, `Value`) - and the upstream keeps only those it knows. A null `Value` resets the setting to the default.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> SetSettingsAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.SetSettingsAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body: the setting's key and its value\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.SetSettingsAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') confirming the change, or the status it was refused with \(403 for a key the user may not set, or a session that is not fresh\)\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.StopWorkflowSeriesAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter,System.Threading.CancellationToken)'></a>

## NodesController\.StopWorkflowSeriesAsync\(UserNodeWorkflowSeriesParameter, CancellationToken\) Method

Starts no further run of the signed\-in user's repeated runs; the current one goes on to its end \(18 §5\.6\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> StopWorkflowSeriesAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter? userNodeWorkflowSeriesParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.StopWorkflowSeriesAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter,System.Threading.CancellationToken).userNodeWorkflowSeriesParameter'></a>

`userNodeWorkflowSeriesParameter` [UserNodeWorkflowSeriesParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeWorkflowSeriesParameter')

The identifier of the repeated runs\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.StopWorkflowSeriesAsync(DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding their state, 400 without an identifier, 409 when they have ended, or the status the change was refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.UpdateSetupAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken)'></a>

## NodesController\.UpdateSetupAsync\(JsonObject, CancellationToken\) Method

Changes one of the signed\-in user's setups: its name, what it runs, or both \(25 §6\)\.

`Id` travels in the upstream path and is not part of the relayed body; every other member is forwarded as the page sent it.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> UpdateSetupAsync(System.Text.Json.Nodes.JsonObject? jsonObject, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.UpdateSetupAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The body: the identifier of the setup and what changes\.

<a name='DiGi.User.WebAPI.UI.Classes.NodesController.UpdateSetupAsync(System.Text.Json.Nodes.JsonObject,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the setup, 400 without an identifier, or the status the change was refused with\.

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

<a name='DiGi.User.WebAPI.UI.Classes.SettingsNodesModel.ResultsMapUrl'></a>

## SettingsNodesModel\.ResultsMapUrl Property

Gets or sets [ResultsMapUrl](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserWebAPIUIOptions.ResultsMapUrl 'DiGi\.User\.WebAPI\.UI\.Classes\.UserWebAPIUIOptions\.ResultsMapUrl') of the host\.

```csharp
public string? ResultsMapUrl { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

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

The host supplies the sign-in view, `Views/User/Login.cshtml`, in its own layout. The settings views (`Views/User/SettingsAccount`, `SettingsIntegrations`, `SettingsNodes`, `SettingsNodesDownload`) and their entries for the Profile menu of a layout, `Views/Shared/_SettingsMenu`, are shipped by this library; a host may override one by placing its own at the same path, and lists the tabs it offers in [SettingsTabs](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserWebAPIUIOptions.SettingsTabs 'DiGi\.User\.WebAPI\.UI\.Classes\.UserWebAPIUIOptions\.SettingsTabs') (D50).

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

<a name='DiGi.User.WebAPI.UI.Classes.UserController.ChangePasswordAsync(DiGi.User.WebAPI.UI.Classes.UserPasswordParameter,System.Threading.CancellationToken)'></a>

## UserController\.ChangePasswordAsync\(UserPasswordParameter, CancellationToken\) Method

Changes the password of the signed\-in visitor and stores the token the service answers in the session cookie, so this browser stays signed in while every other session of the account ends\.

The service refuses a wrong current password with the same 401 it answers for a session that is over, and the pages treat a 401 as a spent session. So on a 401 the session is asked about with `user/session`: when it is still accepted, the password was the refusal and it is answered as 400 with a `Message`; only a refused session is answered 401. A session that cannot be checked is answered 503. The cookie is left as it is by every refusal.

Both passwords exist in the request body and in the relayed body, and nowhere else: they are never logged, never returned and never written into a view. Do not add request logging to this action.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ChangePasswordAsync(DiGi.User.WebAPI.UI.Classes.UserPasswordParameter? userPasswordParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.ChangePasswordAsync(DiGi.User.WebAPI.UI.Classes.UserPasswordParameter,System.Threading.CancellationToken).userPasswordParameter'></a>

`userPasswordParameter` [UserPasswordParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserPasswordParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserPasswordParameter')

The current password, the new one and the choice about the personal access tokens\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.ChangePasswordAsync(DiGi.User.WebAPI.UI.Classes.UserPasswordParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') that is empty on success, the new session being carried in the cookie; 400 with a `Message` for a wrong current password or a refused new one; 401 without a session; 429 with `Retry-After` at a limit of failures; 502 for an answer that is none of the service's; 503 when the service or the session cannot be checked; otherwise the service's status\.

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

<a name='DiGi.User.WebAPI.UI.Classes.UserController.CreateModelAsync(DiGi.User.WebAPI.UI.Classes.UserModelCreateParameter,System.Threading.CancellationToken)'></a>

## UserController\.CreateModelAsync\(UserModelCreateParameter, CancellationToken\) Method

Adds an AI model of the signed\-in visitor\.

For a cloud service the API key is sealed here (`Create.EncryptedModelKey` of DiGi.Harness), bound to the visitor's email, the new connection's identifier and the service, and only the sealed bytes and the last four characters are sent on. Without a usable `ModelKeys.json` the answer is 503 and nothing is sent. The key is never logged, returned or put into an error.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> CreateModelAsync(DiGi.User.WebAPI.UI.Classes.UserModelCreateParameter? userModelCreateParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.CreateModelAsync(DiGi.User.WebAPI.UI.Classes.UserModelCreateParameter,System.Threading.CancellationToken).userModelCreateParameter'></a>

`userModelCreateParameter` [UserModelCreateParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserModelCreateParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserModelCreateParameter')

The connection to add\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.CreateModelAsync(DiGi.User.WebAPI.UI.Classes.UserModelCreateParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The identifier of the new connection as JSON; 400 for a body that cannot be sealed, 401 without a session, 415 when the body is not JSON, 503 when no key can be sealed or the service cannot be reached, or the status the service refused with\.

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

<a name='DiGi.User.WebAPI.UI.Classes.UserController.GetAssistantSettingsAsync(System.Threading.CancellationToken)'></a>

## UserController\.GetAssistantSettingsAsync\(CancellationToken\) Method

Reads the visitor's AI assistant settings and today's use\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetAssistantSettingsAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.GetAssistantSettingsAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The settings and the use as JSON, 401 without a session, or the status the read was refused with\.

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

<a name='DiGi.User.WebAPI.UI.Classes.UserController.GetModelsAsync(System.Threading.CancellationToken)'></a>

## UserController\.GetModelsAsync\(CancellationToken\) Method

Lists the signed\-in visitor's AI models\. The service answers no key, only its last four characters\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> GetModelsAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.GetModelsAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The list as JSON, 401 without a session, or the status the read was refused with\.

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

<a name='DiGi.User.WebAPI.UI.Classes.UserController.LoginPageAsync(string,string,System.Threading.CancellationToken)'></a>

## UserController\.LoginPageAsync\(string, string, CancellationToken\) Method

Returns the sign\-in page\.

Routed at the site root (`/login`) rather than under this controller, because it is a page a visitor is sent to and reads as an address, not one of the session endpoints below.

A visitor who is still signed in has nothing to do here and is sent on to [returnUrl](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserController.LoginPageAsync(string,string,System.Threading.CancellationToken).returnUrl 'DiGi\.User\.WebAPI\.UI\.Classes\.UserController\.LoginPageAsync\(string, string, System\.Threading\.CancellationToken\)\.returnUrl'), unless an action asked for a recent sign-in ([Fresh](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.SignInReason.Fresh 'DiGi\.User\.WebAPI\.UI\.Constants\.SignInReason\.Fresh')). A session the service refuses is cleared, so the header above the form does not show it. When the service cannot say, the form is shown.

The sentence for [reason](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserController.LoginPageAsync(string,string,System.Threading.CancellationToken).reason 'DiGi\.User\.WebAPI\.UI\.Classes\.UserController\.LoginPageAsync\(string, string, System\.Threading\.CancellationToken\)\.reason') is in `ViewData["LoginNotice"]`, which the host's view shows above the form; it is null when there is nothing to say.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> LoginPageAsync(string? returnUrl=null, string? reason=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.LoginPageAsync(string,string,System.Threading.CancellationToken).returnUrl'></a>

`returnUrl` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The page to return to once signed in\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.LoginPageAsync(string,string,System.Threading.CancellationToken).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Why the visitor is here, one of [SignInReason](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.SignInReason 'DiGi\.User\.WebAPI\.UI\.Constants\.SignInReason'); any other value is ignored\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.LoginPageAsync(string,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the sign\-in view, or a redirect to [returnUrl](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserController.LoginPageAsync(string,string,System.Threading.CancellationToken).returnUrl 'DiGi\.User\.WebAPI\.UI\.Classes\.UserController\.LoginPageAsync\(string, string, System\.Threading\.CancellationToken\)\.returnUrl') for a visitor who is signed in\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.LogoutAsync()'></a>

## UserController\.LogoutAsync\(\) Method

Ends the session, clearing the host's cookie and asking the service to revoke the token\.

It takes no cancellation token on purpose: a visitor who leaves the page at once must not cancel the revocation. The call has a limit of its own instead, [LogoutTimeoutSeconds](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.Session.LogoutTimeoutSeconds 'DiGi\.User\.WebAPI\.UI\.Constants\.Session\.LogoutTimeoutSeconds').

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> LogoutAsync();
```

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') confirming that the session has ended\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.RefreshAsync(System.Threading.CancellationToken)'></a>

## UserController\.RefreshAsync\(CancellationToken\) Method

Carries the session forward by exchanging the presented token for a new one\.

This works only while the presented token is still valid: the service issues the new token for the identity carried by the old one, so a session that has already expired cannot be recovered and ends in signing out.

The cookie is deleted only when the service refuses the token (401) or answers 200 without a new one. Every other answer is relayed with the cookie kept (a 403, the edge proxy's refusal, as 502), and an unreachable service answers 503 likewise.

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

<a name='DiGi.User.WebAPI.UI.Classes.UserController.RemoveModelAsync(DiGi.User.WebAPI.UI.Classes.UserModelRemoveParameter,System.Threading.CancellationToken)'></a>

## UserController\.RemoveModelAsync\(UserModelRemoveParameter, CancellationToken\) Method

Removes one of the visitor's AI models and its stored key\.

A JSON POST rather than a DELETE, like every write this relay accepts, so the JSON content-type check guards it too.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> RemoveModelAsync(DiGi.User.WebAPI.UI.Classes.UserModelRemoveParameter? userModelRemoveParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.RemoveModelAsync(DiGi.User.WebAPI.UI.Classes.UserModelRemoveParameter,System.Threading.CancellationToken).userModelRemoveParameter'></a>

`userModelRemoveParameter` [UserModelRemoveParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserModelRemoveParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserModelRemoveParameter')

The connection\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.RemoveModelAsync(DiGi.User.WebAPI.UI.Classes.UserModelRemoveParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 as JSON; 400 without an identifier, 401, 415, or the status the service refused with\.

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

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SealedModelKeyAsync(string,string,System.Guid,string,System.Threading.CancellationToken)'></a>

## UserController\.SealedModelKeyAsync\(string, string, Guid, string, CancellationToken\) Method

Seals an API key for storage, bound to the visitor's email, the connection's identifier and the service it belongs to\.

```csharp
private System.Threading.Tasks.Task<(DiGi.User.WebAPI.UI.Classes.UserModelKeyParameter? UserModelKeyParameter,Microsoft.AspNetCore.Mvc.IActionResult? ActionResult)> SealedModelKeyAsync(string tokenString, string key, System.Guid id, string? provider, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SealedModelKeyAsync(string,string,System.Guid,string,System.Threading.CancellationToken).tokenString'></a>

`tokenString` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The visitor's session token\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SealedModelKeyAsync(string,string,System.Guid,string,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The API key in the clear\. It is not kept, logged or put into an error\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SealedModelKeyAsync(string,string,System.Guid,string,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the connection the key belongs to\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SealedModelKeyAsync(string,string,System.Guid,string,System.Threading.CancellationToken).provider'></a>

`provider` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The service the key belongs to\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SealedModelKeyAsync(string,string,System.Guid,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[UserModelKeyParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserModelKeyParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserModelKeyParameter')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The sealed key to send on, or the result to answer with when nothing can be sealed\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SetAssistantSettingAsync(DiGi.User.WebAPI.UI.Classes.AssistantSettingParameter,System.Threading.CancellationToken)'></a>

## UserController\.SetAssistantSettingAsync\(AssistantSettingParameter, CancellationToken\) Method

Sets or resets one of the visitor's AI assistant settings\. The service decides which settings the visitor may change and in what range\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> SetAssistantSettingAsync(DiGi.User.WebAPI.UI.Classes.AssistantSettingParameter? assistantSettingParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SetAssistantSettingAsync(DiGi.User.WebAPI.UI.Classes.AssistantSettingParameter,System.Threading.CancellationToken).assistantSettingParameter'></a>

`assistantSettingParameter` [AssistantSettingParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.AssistantSettingParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.AssistantSettingParameter')

The setting and its new value\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SetAssistantSettingAsync(DiGi.User.WebAPI.UI.Classes.AssistantSettingParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 when it was stored; 400, 401, 415, or the status the service refused with\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SetModelDefaultAsync(DiGi.User.WebAPI.UI.Classes.UserModelDefaultParameter,System.Threading.CancellationToken)'></a>

## UserController\.SetModelDefaultAsync\(UserModelDefaultParameter, CancellationToken\) Method

Makes one of the visitor's AI models the default of new chats, or clears it\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> SetModelDefaultAsync(DiGi.User.WebAPI.UI.Classes.UserModelDefaultParameter? userModelDefaultParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SetModelDefaultAsync(DiGi.User.WebAPI.UI.Classes.UserModelDefaultParameter,System.Threading.CancellationToken).userModelDefaultParameter'></a>

`userModelDefaultParameter` [UserModelDefaultParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserModelDefaultParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserModelDefaultParameter')

The connection\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SetModelDefaultAsync(DiGi.User.WebAPI.UI.Classes.UserModelDefaultParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 as JSON; 400 without an identifier, 401, 415, or the status the service refused with\.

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

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SettingsAccountAsync(System.Threading.CancellationToken)'></a>

## UserController\.SettingsAccountAsync\(CancellationToken\) Method

Returns the Account tab: the profile of the signed\-in visitor \(first and last name\) and the change of the password, and later the sessions and the account deletion\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> SettingsAccountAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SettingsAccountAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the Account view, 404 when this host does not offer the tab, a redirect to the sign\-in page carrying this address as `returnUrl`, or 503 when the session cannot be checked\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SettingsIntegrationsAsync(System.Threading.CancellationToken)'></a>

## UserController\.SettingsIntegrationsAsync\(CancellationToken\) Method

Returns the Integrations tab: the personal access tokens for scripts and AI models, and later the AI permissions and the AI models \(D51\)\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> SettingsIntegrationsAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SettingsIntegrationsAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the Integrations view, 404 when this host does not offer the tab, a redirect to the sign\-in page carrying this address as `returnUrl`, or 503 when the session cannot be checked\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SettingsNodesAsync(System.Threading.CancellationToken)'></a>

## UserController\.SettingsNodesAsync\(CancellationToken\) Method

Returns the Nodes tab: the visitor's machines, running a calculation, the jobs and the activity\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> SettingsNodesAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SettingsNodesAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the Nodes view, 404 when this host does not offer the tab, a redirect to the sign\-in page carrying this address as `returnUrl`, or 503 when the session cannot be checked\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SettingsNodesDownloadAsync(System.Threading.CancellationToken)'></a>

## UserController\.SettingsNodesDownloadAsync\(CancellationToken\) Method

Returns the download page of the tray application, part of the Nodes tab\.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> SettingsNodesDownloadAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SettingsNodesDownloadAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the download view, 404 when this host does not offer the Nodes tab, a redirect to the sign\-in page carrying this address as `returnUrl`, or 503 when the session cannot be checked\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SettingsNodesPairAsync(System.Threading.CancellationToken)'></a>

## UserController\.SettingsNodesPairAsync\(CancellationToken\) Method

Returns the Nodes view in pairing mode \- the page the tray's pairing link opens with a `code` query\. The code itself is not read here: `digiUser.setupNodePairing` of `user.js` takes it out of the address bar and the browser history at once, and the panel of the view is DiGi\-Organization/DiGi\.User\.WebAPI\.UI\#5\.

This page is never cached and never carries a referrer, whatever the answer is: the code in the query is single-use and short-lived, and it must not linger in a browser cache or leak in a `Referer` header (10 §2.1).

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> SettingsNodesPairAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SettingsNodesPairAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
An [Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult') holding the Nodes view with [Pairing](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.SettingsNodesModel.Pairing 'DiGi\.User\.WebAPI\.UI\.Classes\.SettingsNodesModel\.Pairing') set, 404 when this host does not offer the tab, a redirect to the sign\-in page carrying this address as `returnUrl`, or 503 when the session cannot be checked\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SettingsPageAsync(string,System.Threading.CancellationToken)'></a>

## UserController\.SettingsPageAsync\(string, CancellationToken\) Method

Answers everything a settings tab route must answer before its view: 404 for a tab this host does not offer in [SettingsTabs](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserWebAPIUIOptions.SettingsTabs 'DiGi\.User\.WebAPI\.UI\.Classes\.UserWebAPIUIOptions\.SettingsTabs'), what [RequireSessionAsync\(this Controller, IHttpClientFactory, CancellationToken\)](DiGi.User.WebAPI.UI.md#DiGi.User.WebAPI.UI.Modify.RequireSessionAsync(thisMicrosoft.AspNetCore.Mvc.Controller,System.Net.Http.IHttpClientFactory,System.Threading.CancellationToken) 'DiGi\.User\.WebAPI\.UI\.Modify\.RequireSessionAsync\(this Microsoft\.AspNetCore\.Mvc\.Controller, System\.Net\.Http\.IHttpClientFactory, System\.Threading\.CancellationToken\)') answers when the session is missing, ended or cannot be checked, or null when the caller may return its view\.

The tab check comes first, so a tab the host does not list is a 404 whatever the visitor holds, and nothing is asked of the service for it.

```csharp
private System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult?> SettingsPageAsync(string settingsTab, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SettingsPageAsync(string,System.Threading.CancellationToken).settingsTab'></a>

`settingsTab` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The key of the tab, one of [SettingsTab](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.SettingsTab 'DiGi\.User\.WebAPI\.UI\.Constants\.SettingsTab')\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.SettingsPageAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The result to answer with, or null when the caller returns its view\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.UpdateModelAsync(DiGi.User.WebAPI.UI.Classes.UserModelUpdateParameter,System.Threading.CancellationToken)'></a>

## UserController\.UpdateModelAsync\(UserModelUpdateParameter, CancellationToken\) Method

Changes the name or the model of one of the visitor's AI models, and replaces its key when one is given\.

A new key is sealed to the service the stored connection names, read from the service first, so the browser cannot bind a key to another one.

```csharp
public System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> UpdateModelAsync(DiGi.User.WebAPI.UI.Classes.UserModelUpdateParameter? userModelUpdateParameter, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.WebAPI.UI.Classes.UserController.UpdateModelAsync(DiGi.User.WebAPI.UI.Classes.UserModelUpdateParameter,System.Threading.CancellationToken).userModelUpdateParameter'></a>

`userModelUpdateParameter` [UserModelUpdateParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserModelUpdateParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserModelUpdateParameter')

The connection and its new values\.

<a name='DiGi.User.WebAPI.UI.Classes.UserController.UpdateModelAsync(DiGi.User.WebAPI.UI.Classes.UserModelUpdateParameter,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

A cancellation token that can be used by the caller to cancel the asynchronous operation\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Microsoft\.AspNetCore\.Mvc\.IActionResult](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.iactionresult 'Microsoft\.AspNetCore\.Mvc\.IActionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
200 as JSON; 400 for a body that cannot be sent, 401, 404 for a connection the visitor does not have, 415, 503, or the status the service refused with\.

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

<a name='DiGi.User.WebAPI.UI.Classes.UserModelCreateParameter'></a>

## UserModelCreateParameter Class

What the browser posts to add an AI model, `POST /user/models` of this host\.

[Key](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserModelCreateParameter.Key 'DiGi\.User\.WebAPI\.UI\.Classes\.UserModelCreateParameter\.Key') is a secret: it exists in the request body only, is sealed before anything leaves this host, and is never logged or answered.

```csharp
public class UserModelCreateParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserModelCreateParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserModelCreateParameter.Key'></a>

## UserModelCreateParameter\.Key Property

Gets or sets the API key of a cloud service, in the clear\.

```csharp
public string? Key { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserModelCreateParameter.Kind'></a>

## UserModelCreateParameter\.Kind Property

Gets or sets the kind of connection, one of [UserModel](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.UserModel 'DiGi\.User\.WebAPI\.UI\.Constants\.UserModel'): a cloud service or the visitor's own computer\.

```csharp
public int Kind { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.UI.Classes.UserModelCreateParameter.Model'></a>

## UserModelCreateParameter\.Model Property

Gets or sets the model\.

```csharp
public string? Model { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserModelCreateParameter.Name'></a>

## UserModelCreateParameter\.Name Property

Gets or sets the name the visitor gives the connection\.

```csharp
public string? Name { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserModelCreateParameter.NodeId'></a>

## UserModelCreateParameter\.NodeId Property

Gets or sets the machine of a model on the visitor's computer\.

```csharp
public System.Nullable<System.Guid> NodeId { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserModelCreateParameter.Provider'></a>

## UserModelCreateParameter\.Provider Property

Gets or sets the service of a cloud connection\.

```csharp
public string? Provider { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserModelDefaultParameter'></a>

## UserModelDefaultParameter Class

What the browser posts to set or clear the default AI model, `POST /user/models/default` of this host\.

```csharp
public class UserModelDefaultParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserModelDefaultParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserModelDefaultParameter.Id'></a>

## UserModelDefaultParameter\.Id Property

Gets or sets the identifier of the connection\.

```csharp
public System.Nullable<System.Guid> Id { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserModelDefaultParameter.IsDefault'></a>

## UserModelDefaultParameter\.IsDefault Property

Gets or sets whether the connection is the default; null means true, false returns new chats to DiGi's model\.

```csharp
public System.Nullable<bool> IsDefault { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserModelKeyParameter'></a>

## UserModelKeyParameter Class

The sealed key inside the body the relay sends to the user service\.

The service stores it and cannot open it: it is sealed on this web server (`Create.EncryptedModelKey` of DiGi.Harness), and only a host that holds the same secrets opens it.

The property names are the wire contract of `UserModelKeyParameter` of DiGi.User.WebAPI. The relay reaches that service over HTTP only, so nothing checks them at compile time and a rename on either side fails silently: diff them by hand whenever either moves (Coding - WebAPI Contracts, section 5).

```csharp
public class UserModelKeyParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserModelKeyParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserModelKeyParameter.Encrypted'></a>

## UserModelKeyParameter\.Encrypted Property

Gets or sets the ciphertext followed by its tag, as Base64\.

```csharp
public string? Encrypted { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserModelKeyParameter.Hint'></a>

## UserModelKeyParameter\.Hint Property

Gets or sets the last four characters of the key, shown so the owner recognizes it\.

```csharp
public string? Hint { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserModelKeyParameter.Nonce'></a>

## UserModelKeyParameter\.Nonce Property

Gets or sets the nonce, as Base64\.

```csharp
public string? Nonce { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserModelKeyParameter.Version'></a>

## UserModelKeyParameter\.Version Property

Gets or sets the number of the secret that sealed the key\.

```csharp
public int Version { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.UI.Classes.UserModelParameter'></a>

## UserModelParameter Class

The body the relay sends to `POST user/models` and `POST user/models/{id}/update` of the user service\. It never holds a key in the clear\.

The property names are the wire contract of `UserModelParameter` of DiGi.User.WebAPI. The relay reaches that service over HTTP only, so nothing checks them at compile time and a rename on either side fails silently: diff them by hand whenever either moves (Coding - WebAPI Contracts, section 5).

```csharp
public class UserModelParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserModelParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserModelParameter.Id'></a>

## UserModelParameter\.Id Property

Gets or sets the identifier of a new connection, created by the relay because the key is sealed to it; unused by a change, which names it in the route\.

```csharp
public System.Nullable<System.Guid> Id { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserModelParameter.Key'></a>

## UserModelParameter\.Key Property

Gets or sets the sealed key; null for a model on the visitor's computer, and for a change that keeps the stored key\.

```csharp
public DiGi.User.WebAPI.UI.Classes.UserModelKeyParameter? Key { get; set; }
```

#### Property Value
[UserModelKeyParameter](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserModelKeyParameter 'DiGi\.User\.WebAPI\.UI\.Classes\.UserModelKeyParameter')

<a name='DiGi.User.WebAPI.UI.Classes.UserModelParameter.Kind'></a>

## UserModelParameter\.Kind Property

Gets or sets the kind of a new connection as the number of the service's `UserModelKind` \([UserModel](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.UserModel 'DiGi\.User\.WebAPI\.UI\.Constants\.UserModel')\)\.

```csharp
public int Kind { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.WebAPI.UI.Classes.UserModelParameter.Model'></a>

## UserModelParameter\.Model Property

Gets or sets the model\.

```csharp
public string? Model { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserModelParameter.Name'></a>

## UserModelParameter\.Name Property

Gets or sets the name of the connection\.

```csharp
public string? Name { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserModelParameter.NodeId'></a>

## UserModelParameter\.NodeId Property

Gets or sets the machine of a model on the visitor's computer; null for a cloud service\.

```csharp
public System.Nullable<System.Guid> NodeId { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserModelParameter.Provider'></a>

## UserModelParameter\.Provider Property

Gets or sets the service a cloud key belongs to; null for a model on the visitor's computer and for a change\.

```csharp
public string? Provider { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserModelRemoveParameter'></a>

## UserModelRemoveParameter Class

What the browser posts to remove an AI model, `POST /user/models/remove` of this host\.

```csharp
public class UserModelRemoveParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserModelRemoveParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserModelRemoveParameter.Id'></a>

## UserModelRemoveParameter\.Id Property

Gets or sets the identifier of the connection\.

```csharp
public System.Nullable<System.Guid> Id { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserModelUpdateParameter'></a>

## UserModelUpdateParameter Class

What the browser posts to change an AI model, `POST /user/models/update` of this host\.

[Key](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserModelUpdateParameter.Key 'DiGi\.User\.WebAPI\.UI\.Classes\.UserModelUpdateParameter\.Key') is a secret: it exists in the request body only, is sealed before anything leaves this host, and is never logged or answered.

```csharp
public class UserModelUpdateParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserModelUpdateParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserModelUpdateParameter.Id'></a>

## UserModelUpdateParameter\.Id Property

Gets or sets the identifier of the connection\.

```csharp
public System.Nullable<System.Guid> Id { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserModelUpdateParameter.Key'></a>

## UserModelUpdateParameter\.Key Property

Gets or sets a new API key in the clear, or null to keep the stored one\.

```csharp
public string? Key { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserModelUpdateParameter.Model'></a>

## UserModelUpdateParameter\.Model Property

Gets or sets the model\.

```csharp
public string? Model { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserModelUpdateParameter.Name'></a>

## UserModelUpdateParameter\.Name Property

Gets or sets the name of the connection\.

```csharp
public string? Name { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeApprovalParameter'></a>

## UserNodeApprovalParameter Class

The body the page posts to run a request of an AI model that waits for the user's answer, of a job or of a workflow \(19 §5\)\.

[Id](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeApprovalParameter.Id 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeApprovalParameter\.Id') travels in the upstream path (`POST node/user/jobs/{id}/approve`); the other two are the members of the upstream's `NodeApprovalRequest`.

```csharp
public class UserNodeApprovalParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserNodeApprovalParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeApprovalParameter.Always'></a>

## UserNodeApprovalParameter\.Always Property

Gets or sets a value indicating whether the answer also makes a rule that allows the same run without asking\.

```csharp
public System.Nullable<bool> Always { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeApprovalParameter.Id'></a>

## UserNodeApprovalParameter\.Id Property

Gets or sets the identifier of the waiting job or workflow\.

```csharp
public System.Nullable<System.Guid> Id { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeApprovalParameter.NodeId'></a>

## UserNodeApprovalParameter\.NodeId Property

Gets or sets the machine the user chose in place of the requested one, or null to run the request as it is stored\.

```csharp
public System.Nullable<System.Guid> NodeId { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeArtifactPinParameter'></a>

## UserNodeArtifactPinParameter Class

The body the page posts to keep one of the signed\-in user's artifacts, or to release it\.

```csharp
public class UserNodeArtifactPinParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserNodeArtifactPinParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeArtifactPinParameter.Pinned'></a>

## UserNodeArtifactPinParameter\.Pinned Property

Gets or sets the answer whether the artifact is kept\.

```csharp
public System.Nullable<bool> Pinned { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeArtifactPinParameter.Sha256'></a>

## UserNodeArtifactPinParameter\.Sha256 Property

Gets or sets the identifier of the artifact\.

```csharp
public string? Sha256 { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeDefaultParameter'></a>

## UserNodeDefaultParameter Class

The body the page posts to make a machine the default machine of the signed\-in user's account, or to stop \(D58\)\.

[Id](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeDefaultParameter.Id 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeDefaultParameter\.Id') travels in the upstream path (`POST node/user/nodes/{id}/default`) and is never part of the relayed body; [IsDefault](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeDefaultParameter.IsDefault 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeDefaultParameter\.IsDefault') is relayed as the `IsDefault` member of the upstream's `NodeDefaultRequest`. A body without both members is refused here with 400: the upstream cannot tell an unanswered question from "no longer the default".

```csharp
public class UserNodeDefaultParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserNodeDefaultParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeDefaultParameter.Id'></a>

## UserNodeDefaultParameter\.Id Property

Gets or sets the identifier of the machine\.

```csharp
public System.Nullable<System.Guid> Id { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeDefaultParameter.IsDefault'></a>

## UserNodeDefaultParameter\.IsDefault Property

Gets or sets the answer whether the machine is to be the default machine\.

```csharp
public System.Nullable<bool> IsDefault { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeDenialParameter'></a>

## UserNodeDenialParameter Class

The body the page posts to deny a request of an AI model that waits for the user's answer, of a job or of a workflow \(19 §5\)\.

Only [Id](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeDenialParameter.Id 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeDenialParameter\.Id') is read: it travels in the upstream path (`POST node/user/jobs/{id}/deny`), and the relayed body is the empty JSON object the upstream route requires the content type of.

```csharp
public class UserNodeDenialParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserNodeDenialParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeDenialParameter.Id'></a>

## UserNodeDenialParameter\.Id Property

Gets or sets the identifier of the waiting job or workflow\.

```csharp
public System.Nullable<System.Guid> Id { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeDisputeClearParameter'></a>

## UserNodeDisputeClearParameter Class

The body the page posts to clear the dispute mark of one of the signed\-in user's machines\.

Only [Id](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeDisputeClearParameter.Id 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeDisputeClearParameter\.Id') is read: it travels in the upstream path (`node/user/nodes/{id}/dispute/clear`).

```csharp
public class UserNodeDisputeClearParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserNodeDisputeClearParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeDisputeClearParameter.Id'></a>

## UserNodeDisputeClearParameter\.Id Property

Gets or sets the identifier of the machine whose mark is to be cleared\.

```csharp
public System.Nullable<System.Guid> Id { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeJobCancelParameter'></a>

## UserNodeJobCancelParameter Class

The body the page posts to cancel one of the signed\-in user's jobs\.

Only [Id](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeJobCancelParameter.Id 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeJobCancelParameter\.Id') is read: it travels in the upstream path (`POST node/user/jobs/{id}/cancel`), and the relayed body is the empty JSON object the upstream route requires the content type of.

```csharp
public class UserNodeJobCancelParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserNodeJobCancelParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeJobCancelParameter.Id'></a>

## UserNodeJobCancelParameter\.Id Property

Gets or sets the identifier of the job to cancel\.

```csharp
public System.Nullable<System.Guid> Id { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeJobRerunParameter'></a>

## UserNodeJobRerunParameter Class

The body the page posts to run an ended job of the signed\-in user again\.

[Id](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeJobRerunParameter.Id 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeJobRerunParameter\.Id') travels in the upstream path (`POST node/user/jobs/{id}/rerun`) and is never part of the relayed body; [PackageId](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeJobRerunParameter.PackageId 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeJobRerunParameter\.PackageId'), [RequestId](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeJobRerunParameter.RequestId 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeJobRerunParameter\.RequestId') and [MemoryLimitMiB](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeJobRerunParameter.MemoryLimitMiB 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeJobRerunParameter\.MemoryLimitMiB') are relayed as the members of the upstream's `NodeJobRerunRequest`, each omitted when it was not given (D102: sending the newest version as `PackageId` starts the run without a checkpoint).

```csharp
public class UserNodeJobRerunParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserNodeJobRerunParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeJobRerunParameter.Id'></a>

## UserNodeJobRerunParameter\.Id Property

Gets or sets the identifier of the job to run again\.

```csharp
public System.Nullable<System.Guid> Id { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeJobRerunParameter.MemoryLimitMiB'></a>

## UserNodeJobRerunParameter\.MemoryLimitMiB Property

Gets or sets the memory the new job may use, in MiB, or null for the limit of the package \(25 §2\)\.

```csharp
public System.Nullable<int> MemoryLimitMiB { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeJobRerunParameter.PackageId'></a>

## UserNodeJobRerunParameter\.PackageId Property

Gets or sets another package version to run, or null for the same one\.

```csharp
public System.Nullable<System.Guid> PackageId { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeJobRerunParameter.RequestId'></a>

## UserNodeJobRerunParameter\.RequestId Property

Gets or sets the identifier of the request; a repeat answers the job it already created\.

```csharp
public System.Nullable<System.Guid> RequestId { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeMachineSettingsParameter'></a>

## UserNodeMachineSettingsParameter Class

The body the page posts to rename a machine of the signed\-in user or to change its load limits \(DiGi\.Node D179\)\.

[Id](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeMachineSettingsParameter.Id 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeMachineSettingsParameter\.Id') travels in the upstream path (`POST node/user/nodes/{id}/settings`) and is never part of the relayed body; the other members are relayed as the members of the upstream's `NodeSettingsRequest`, and one that is left out is not changed. The upstream checks the values.

```csharp
public class UserNodeMachineSettingsParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserNodeMachineSettingsParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeMachineSettingsParameter.DisplayName'></a>

## UserNodeMachineSettingsParameter\.DisplayName Property

Gets or sets the new name, an empty text for the Windows name, or null to keep it\.

```csharp
public string? DisplayName { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeMachineSettingsParameter.Id'></a>

## UserNodeMachineSettingsParameter\.Id Property

Gets or sets the identifier of the machine\.

```csharp
public System.Nullable<System.Guid> Id { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeMachineSettingsParameter.MaxCpuPercent'></a>

## UserNodeMachineSettingsParameter\.MaxCpuPercent Property

Gets or sets the new processor share for all jobs in percent, or null to keep it\.

```csharp
public System.Nullable<int> MaxCpuPercent { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeMachineSettingsParameter.MaxMemoryPercent'></a>

## UserNodeMachineSettingsParameter\.MaxMemoryPercent Property

Gets or sets the new memory share for all jobs in percent, or null to keep it\.

```csharp
public System.Nullable<int> MaxMemoryPercent { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeRemoveParameter'></a>

## UserNodeRemoveParameter Class

The body the page posts to remove one of the signed\-in user's machines\.

Only [Id](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeRemoveParameter.Id 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeRemoveParameter\.Id') is read: it travels in the upstream query (`DELETE node/user/nodes?id=`), so the relayed request carries no body of its own.

```csharp
public class UserNodeRemoveParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserNodeRemoveParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeRemoveParameter.Id'></a>

## UserNodeRemoveParameter\.Id Property

Gets or sets the identifier of the machine to remove\.

```csharp
public System.Nullable<System.Guid> Id { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeRunRemoveParameter'></a>

## UserNodeRunRemoveParameter Class

The body the page posts to delete one of the signed\-in user's ended jobs or workflows\.

Only [Id](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeRunRemoveParameter.Id 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeRunRemoveParameter\.Id') is read: it travels in the upstream query (`DELETE node/user/jobs?id=` or `node/user/workflows?id=`), so the relayed request carries no body of its own.

```csharp
public class UserNodeRunRemoveParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserNodeRunRemoveParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeRunRemoveParameter.Id'></a>

## UserNodeRunRemoveParameter\.Id Property

Gets or sets the identifier of the job or workflow to delete\.

```csharp
public System.Nullable<System.Guid> Id { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeSetupRemoveParameter'></a>

## UserNodeSetupRemoveParameter Class

The body the page posts to delete one of the signed\-in user's saved setups\.

Only [Id](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeSetupRemoveParameter.Id 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeSetupRemoveParameter\.Id') is read: it travels in the upstream query (`DELETE node/user/setups?id=`), so the relayed request carries no body of its own.

```csharp
public class UserNodeSetupRemoveParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserNodeSetupRemoveParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeSetupRemoveParameter.Id'></a>

## UserNodeSetupRemoveParameter\.Id Property

Gets or sets the identifier of the setup to delete\.

```csharp
public System.Nullable<System.Guid> Id { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowCancelParameter'></a>

## UserNodeWorkflowCancelParameter Class

The body the page posts to cancel one of the signed\-in user's workflows\.

Only [Id](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowCancelParameter.Id 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeWorkflowCancelParameter\.Id') is read: it travels in the upstream path (`POST node/user/workflows/{id}/cancel`), and the relayed body is the empty JSON object the upstream route requires the content type of.

```csharp
public class UserNodeWorkflowCancelParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserNodeWorkflowCancelParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowCancelParameter.Id'></a>

## UserNodeWorkflowCancelParameter\.Id Property

Gets or sets the identifier of the workflow to cancel\.

```csharp
public System.Nullable<System.Guid> Id { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowPauseParameter'></a>

## UserNodeWorkflowPauseParameter Class

The body the page posts to pause one of the signed\-in user's workflows, or to let it go on\.

Only [Id](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowPauseParameter.Id 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeWorkflowPauseParameter\.Id') is read: it travels in the upstream path (`POST node/user/workflows/{id}/pause` or `/resume`), and the relayed body is the empty JSON object the upstream routes require the content type of.

```csharp
public class UserNodeWorkflowPauseParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserNodeWorkflowPauseParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowPauseParameter.Id'></a>

## UserNodeWorkflowPauseParameter\.Id Property

Gets or sets the identifier of the workflow\.

```csharp
public System.Nullable<System.Guid> Id { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter'></a>

## UserNodeWorkflowSeriesParameter Class

The body the page posts to pause, resume, stop or cancel the signed\-in user's repeated runs of a workflow\.

Only [Id](DiGi.User.WebAPI.UI.Classes.md#DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter.Id 'DiGi\.User\.WebAPI\.UI\.Classes\.UserNodeWorkflowSeriesParameter\.Id') is read: it travels in the upstream path (`POST node/user/workflows/series/{id}/pause` and the others), and the relayed body is the empty JSON object the upstream routes require the content type of.

```csharp
public class UserNodeWorkflowSeriesParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserNodeWorkflowSeriesParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserNodeWorkflowSeriesParameter.Id'></a>

## UserNodeWorkflowSeriesParameter\.Id Property

Gets or sets the identifier of the repeated runs\.

```csharp
public System.Nullable<System.Guid> Id { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserPasswordParameter'></a>

## UserPasswordParameter Class

The body the settings page posts to change the password of the signed\-in visitor, relayed to the user authentication service\.

These property names are the wire contract of `POST /user/password/change` and must match `DiGi.User.WebAPI.Classes.UserPasswordParameter`. The relay reaches that service over HTTP only, so nothing checks them at compile time (Coding - WebAPI Contracts, section 5).

The account is not named here: it is the one the session cookie names. The rules of a new password are the service's to apply.

```csharp
public class UserPasswordParameter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → UserPasswordParameter
### Properties

<a name='DiGi.User.WebAPI.UI.Classes.UserPasswordParameter.CurrentPassword'></a>

## UserPasswordParameter\.CurrentPassword Property

Gets or sets the password the account has now\.

```csharp
public string? CurrentPassword { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserPasswordParameter.EndAccessTokens'></a>

## UserPasswordParameter\.EndAccessTokens Property

Gets or sets whether the personal access tokens of the account end with the password; null ends them\.

```csharp
public System.Nullable<bool> EndAccessTokens { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.WebAPI.UI.Classes.UserPasswordParameter.NewPassword'></a>

## UserPasswordParameter\.NewPassword Property

Gets or sets the password to set\.

```csharp
public string? NewPassword { get; set; }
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

<a name='DiGi.User.WebAPI.UI.Classes.UserWebAPIUIOptions.ResultsMapUrl'></a>

## UserWebAPIUIOptions\.ResultsMapUrl Property

Gets or sets the address of the results map page of a workflow, which \<b\>Show on map\</b\> of the Nodes tab opens with `?id=`: a path of this host \(`~/nodes/map`\) or the full address of the host that has the page\. A host that sets nothing shows no such entry\.

```csharp
public string? ResultsMapUrl { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.WebAPI.UI.Classes.UserWebAPIUIOptions.SettingsTabs'></a>

## UserWebAPIUIOptions\.SettingsTabs Property

Gets or sets the settings tabs this host offers: the keys of [SettingsTab](DiGi.User.WebAPI.UI.Constants.md#DiGi.User.WebAPI.UI.Constants.SettingsTab 'DiGi\.User\.WebAPI\.UI\.Constants\.SettingsTab')\. A tab that is not listed answers 404 and is missing from the Profile menu \(`_SettingsMenu`\); a host that sets nothing offers all three, so it behaves as it did before the tabs existed\.

```csharp
public string[] SettingsTabs { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')