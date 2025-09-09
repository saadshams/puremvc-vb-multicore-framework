Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports PureMVC.Patterns.Proxy

Namespace PureMVCTests
    <TestClass>
    Public Class ProxyTest
        <TestMethod>
        Sub TestNameAccessor()
            Dim proxy As New Proxy("TestProxy")
            
            Assert.AreEqual("TestProxy", proxy.ProxyName, "")
        End Sub
        
        <TestMethod>
        Sub TestDataAccessory()
            Dim proxy As New Proxy("colors")
            proxy.Data = New String() { "red", "green", "blue" }
            
            Dim data As String() = CType(proxy.Data, String())
            Assert.IsTrue(data.Length = 3, "Expecting data.Length == 3")
            Assert.IsTrue(data(0) = "red", "Expecting data(0) == 'red'")
            Assert.IsTrue(data(1) = "green", "Expecting data(1) == 'green'")
            Assert.IsTrue(data(2) = "blue", "Expecting data(2) == 'blue'")
        End Sub
        
        <TestMethod>
        Sub TestConstructor()
            Dim proxy As New Proxy("colors", New String() {"red", "green", "blue"})
            
            Dim data As String() = CType(proxy.Data, String())
            Assert.IsNotNull(proxy, "Expecting proxy not null")
            Assert.IsTrue(proxy.ProxyName = "colors", "Expecting proxy.ProxyName == 'colors'")
            Assert.IsTrue(data.Length = 3, "Expecting data.Length == 3")
            Assert.IsTrue(data(0) = "red", "Expecting data(0) == 'red'")
            Assert.IsTrue(data(1) = "green", "Expecting data(1) == 'green'")
            Assert.IsTrue(data(2) = "blue", "Expecting data(2) == 'blue'")
        End Sub
    End Class
End Namespace
