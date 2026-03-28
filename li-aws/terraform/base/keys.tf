resource "tls_private_key" "bastion_key" {
  algorithm = "RSA"
  rsa_bits  = 4096
}

resource "aws_key_pair" "bastion_key" {
  key_name   = "bastion-${var.env.names.single}"
  public_key = tls_private_key.bastion_key.public_key_openssh
}

resource "tls_private_key" "bitbucket_key" {
  algorithm = "RSA"
  rsa_bits  = 2048
}

resource "aws_key_pair" "bitbucket_key" {
  key_name   = "bastion-bitbucket-${var.env.names.single}"
  public_key = tls_private_key.bitbucket_key.public_key_openssh
}
