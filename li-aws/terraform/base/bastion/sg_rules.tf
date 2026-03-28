module "sg_rule_ssh" {
  source = "../../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 22
    to_port           = 22
    cidr_blocks       = var.instance.env.cidr_blocks.gbs_allowed
    security_group_id = module.sg_bastion.id
    description       = "Allow SSH access for allowed IPs"
  }
}

module "sg_rule_packer_ssh" {
  source = "../../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 22
    to_port           = 22
    cidr_blocks       = var.instance.env.cidr_blocks.bke
    security_group_id = module.sg_packer.id
    description       = "Allow SSH access from Packer subnet"
  }
}

module "sg_rule_packer_rdp" {
  source = "../../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 3389
    to_port           = 3389
    cidr_blocks       = var.instance.env.cidr_blocks.bke
    security_group_id = module.sg_packer.id
    description       = "Allow RDP access from Packer subnet"
  }
}

module "sg_rule_packer_winrm_https" {
  source = "../../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 5986
    to_port           = 5986
    cidr_blocks       = var.instance.env.cidr_blocks.bke
    security_group_id = module.sg_packer.id
    description       = "Allow WINRM HTTPS access from Packer subnet"
  }
}

module "sg_rule_packer_winrm_http" {
  source = "../../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 5985
    to_port           = 5985
    cidr_blocks       = var.instance.env.cidr_blocks.bke
    security_group_id = module.sg_packer.id
    description       = "Allow WINRM HTTP access from Packer subnet"
  }
}
