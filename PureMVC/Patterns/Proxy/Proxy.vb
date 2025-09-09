Imports PureMVC.Interfaces

Namespace Patterns.Proxy
    Public Class Proxy
        Implements IProxy
        
        Public Const Name As String = "Proxy"
        
        Public ReadOnly Property ProxyName As String Implements IProxy.ProxyName
        
        Public Property Data As Object Implements IProxy.Data
        
        Public Sub New()
            Me.New(NAME, Nothing)
        End Sub
        
        Public Sub New(proxyName As String)
            Me.New(proxyName, Nothing)
        End Sub
        
        Public Sub New(proxyName As String, data As Object)
            Me.ProxyName = proxyName
            Me.Data = data
        End Sub
        
        Public Overridable Sub OnRegister() Implements IProxy.OnRegister
            
        End Sub
        
        Public Overridable Sub OnRemove() Implements IProxy.OnRemove
            
        End Sub
    End Class
End Namespace