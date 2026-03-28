resource "aws_security_group_rule" "rule" {
  type              = var.rule.type
  from_port         = var.rule.from_port
  to_port           = var.rule.to_port
  protocol          = var.rule.protocol
  cidr_blocks       = var.rule.cidr_blocks
  security_group_id = var.rule.security_group_id
  description       = var.rule.description
}
