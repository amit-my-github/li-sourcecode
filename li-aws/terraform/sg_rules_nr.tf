module "sgr_alb_https_new_relic" {
  source = "../modules/security-groups/rule"
  rule = {
    type              = "ingress"
    protocol          = "TCP"
    from_port         = 443
    to_port           = 443
    cidr_blocks       = var.env.cidr_blocks.new_relic
    security_group_id = module.sg_alb.id
    description       = "New Relic Securitygroup for Application Load Balancer environment: ${var.env.names.full}"
  }
}
