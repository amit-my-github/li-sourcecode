# BASTION
resource "aws_instance" "bastion" {

  ami                         = var.instance.ami
  associate_public_ip_address = var.instance.associate_public_ip_address
  disable_api_termination     = var.instance.disable_api_termination
  iam_instance_profile        = upper("LI-BASTION-${var.instance.env.names.short}")
  instance_type               = var.instance.instance_type
  key_name                    = "bastion-${var.instance.env.names.single}"
  subnet_id                   = var.instance.env.subnets.bke.0
  vpc_security_group_ids      = [module.sg_bastion.id]

  lifecycle {
    prevent_destroy = false
  }

  root_block_device {
    encrypted = true
  }

  tags = {
    be           = "bastion"
    be_bastion   = var.instance.env.names.single
    build_env    = var.instance.env.names.single
    aws_env      = var.instance.env.names.short
    Environment  = var.instance.env.names.full
    Name         = var.instance.hostname
    li           = "fe"
    li_fe        = var.instance.env.names.single
    OS           = "linux"
    OS_linux     = var.instance.env.names.single
    li_hostname  = var.instance.li_hostname
    map-migrated = var.instance.env.map_migrated
  }

}

resource "null_resource" "bastion" {
  depends_on = [
    aws_volume_attachment.data
  ]

  triggers = {
    instance_id = aws_instance.bastion.id
  }

  provisioner "local-exec" {
    command = "ansible-playbook ../../../ansible/configure_bastion.yml --limit=tag_Name_${var.instance.hostname}"
    # UNCOMMENT FOR DEBUGGING
    # on_failure = continue
  }

}
