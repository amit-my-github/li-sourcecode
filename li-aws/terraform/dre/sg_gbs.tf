# GBS
module "sg_dmz" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = var.env.gbs_security_groups.dmz.1
    tag_name    = var.env.gbs_security_groups.dmz.0
    description = "${var.env.gbs_security_groups.dmz.1} Security Group"
    Environment = var.env.names.full
  }
}
module "sg_edg" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = var.env.gbs_security_groups.edg.1
    tag_name    = var.env.gbs_security_groups.edg.0
    description = "${var.env.gbs_security_groups.edg.1} Security Group"
    Environment = var.env.names.full
  }
}
module "sg_bke" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = var.env.gbs_security_groups.bke.1
    tag_name    = var.env.gbs_security_groups.bke.0
    description = "${var.env.gbs_security_groups.bke.1} Security Group"
    Environment = var.env.names.full
  }
}
module "sg_cre" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = var.env.gbs_security_groups.cre.1
    tag_name    = var.env.gbs_security_groups.cre.0
    description = "${var.env.gbs_security_groups.cre.1} Security Group"
    Environment = var.env.names.full
  }
}
