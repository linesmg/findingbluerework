using UnityEngine;
using Epic.OnlineServices;
using Epic.OnlineServices.Auth;
using EpicTransport;

public class EOSBootstrap : MonoBehaviour
{
    private void Start()
    {
        var options = new TransportInitializeOptions
        {
            ProductName = "Finding Blue: Remaster",
            ProductId = "192ee934bc54481c8d1412abdbaf520f",
            ClientId = "xyza7891xytZolwrzD5bSho1CxU3wp9s",
            ClientSecret = "XNnjKuUELxkeg5c035IcN3ScDoBMcXb+BlM5Ql+C4kE",
            SandboxId = "e4d696b2611e4f69a848b1f647791850",
            DeploymentId = "b0feeccad462473da52f8cd2210e4071",

            EncryptionKey = "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef",

            AuthInterfaceCredentialType = LoginCredentialType.ExternalAuth,
            ConnectInterfaceCredentialType = ExternalCredentialType.DeviceidAccessToken,
            DisplayName = "Player"
        };

        EOSManager.Initialize(options);
    }
}
