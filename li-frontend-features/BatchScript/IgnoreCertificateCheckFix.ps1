#################################################
#
# Invoke-WebRequest -SkipCertificateCheck is available in >= 6.0 version. This script replaces certificate validation callback and allows expired or invalid certificate.
#
#################################################

if (-not("IgnoreCertificateCheckFixer" -as [type])) {

# Don't format following block
    add-type -TypeDefinition @"
using System;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

public static class IgnoreCertificateCheckFixer {
	public static bool ReturnTrue(object sender,
		X509Certificate certificate,
		X509Chain chain,
		SslPolicyErrors sslPolicyErrors) { return true; }

	public static RemoteCertificateValidationCallback GetDelegate() {
		return new RemoteCertificateValidationCallback(IgnoreCertificateCheckFixer.ReturnTrue);
	}
}
"@
}

[System.Net.ServicePointManager]::ServerCertificateValidationCallback = [IgnoreCertificateCheckFixer]::GetDelegate()