#### [DiGi\.User\.WebAPI\.UI](DiGi.User.WebAPI.UI.Overview.md 'DiGi\.User\.WebAPI\.UI\.Overview')

## DiGi\.User\.WebAPI\.UI\.Enums Namespace
### Enums

<a name='DiGi.User.WebAPI.UI.Enums.UserSessionState'></a>

## UserSessionState Enum

What the user service says about the session a visitor presents\.

```csharp
public enum UserSessionState
```
### Fields

<a name='DiGi.User.WebAPI.UI.Enums.UserSessionState.Undefined'></a>

`Undefined` 0

Nothing was asked yet\.

<a name='DiGi.User.WebAPI.UI.Enums.UserSessionState.None'></a>

`None` 1

There is no session cookie: nobody is signed in\.

<a name='DiGi.User.WebAPI.UI.Enums.UserSessionState.Active'></a>

`Active` 2

The service accepts the session\.

<a name='DiGi.User.WebAPI.UI.Enums.UserSessionState.Ended'></a>

`Ended` 3

The service refuses the session \(401\): it expired, was revoked, or was issued before the service restarted\.

<a name='DiGi.User.WebAPI.UI.Enums.UserSessionState.Unavailable'></a>

`Unavailable` 4

The service did not say: it could not be reached, failed, or something in front of it answered\. This is never a sign\-out\.