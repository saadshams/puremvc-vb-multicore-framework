Namespace Interfaces
    Public Interface IProxy
        ReadOnly Property ProxyName As String
        Property Data As Object
        
        Sub OnRegister()
        Sub OnRemove()
    End Interface
End Namespace