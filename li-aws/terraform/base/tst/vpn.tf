module "sg_rule_vpn" {
  source = "../../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "UDP"
    from_port         = 1194
    to_port           = 1194
    cidr_blocks       = ["0.0.0.0/0"]
    security_group_id = module.bastion.sg_bastion.id
    description       = "Allow OPENVPN 1194 access for ALL"
  }
}
