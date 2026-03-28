module "sg_bastion" {
  source = "../../modules/security-groups"

  security_group = {
    vpc_id      = var.instance.env.vpc_id
    name        = "SG_BASTION"
    tag_name    = upper("AIENE-D005-B255-NSG-${var.instance.env.names.short}-BKE1-BASTION")
    description = "Bastion security group, winrm, rdp, ssh"
  }
}

module "sg_packer" {
  source = "../../modules/security-groups"

  security_group = {
    vpc_id      = var.instance.env.vpc_id
    name        = "SG_PACKER"
    tag_name    = upper("AIENE-D005-B255-NSG-${var.instance.env.names.short}-BKE1-PACKER")
    description = "Security group for Packer, enables RDP and SSH"
  }
}
