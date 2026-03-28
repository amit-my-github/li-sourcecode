# HTTP
module "sg_alb_http" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 80
    to_port           = 80
    cidr_blocks       = var.env.cidr_blocks.allowed
    security_group_id = module.sg_alb.id
    description       = "Allow HTTP from public, allowed and EIP IPs, for redirect to HTTPS"
  }
}
# HTTPS
module "sg_alb_https" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 443
    to_port           = 443
    cidr_blocks       = var.env.cidr_blocks.allowed
    security_group_id = module.sg_alb.id
    description       = "Allow HTTPS from public, Allowed block and EIP IPs (for access from internal machines)"
  }
}
# PING FEDERATE
module "sgr_ping_federate_9999" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 9999
    to_port           = 9999
    cidr_blocks       = concat(var.env.cidr_blocks.dmz, var.env.cidr_blocks.bke)
    security_group_id = module.sg_ping_federate.id
    description       = "Allow Ping Federate APP, protocol: tcp, port: 9999"
  }
}
module "sgr_ping_federate_9031" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 9031
    to_port           = 9031
    cidr_blocks       = concat(var.env.cidr_blocks.dmz, var.env.cidr_blocks.bke, var.env.cidr_blocks.edg)
    security_group_id = module.sg_ping_federate.id
    description       = "Allow Ping Federate SP, protocol: tcp, port: 9031"
  }
}
module "sgr_ping_federate_7600" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 7600
    to_port           = 7600
    cidr_blocks       = concat(var.env.cidr_blocks.dmz, var.env.cidr_blocks.bke)
    security_group_id = module.sg_ping_federate.id
    description       = "Allow Ping Federate Cluster communication, protocol: tcp, port: 7600"
  }
}
module "sgr_ping_federate_7700" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 7700
    to_port           = 7700
    cidr_blocks       = concat(var.env.cidr_blocks.dmz, var.env.cidr_blocks.bke)
    security_group_id = module.sg_ping_federate.id
    description       = "Allow Ping Federate Cluster communication, protocol: tcp, port: 7600"
  }
}
