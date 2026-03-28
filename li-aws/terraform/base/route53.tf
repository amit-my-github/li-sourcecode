# PRIVATE
# ZONE
module "route53_zone_private" {
  source = "../../modules/route53/zone/private"

  private_zone = {
    vpc_id     = var.env.vpc_id
    vpc_region = var.env.region
    name       = var.env.domains.private
    comment    = "Private zone for ${var.env.domains.private}"
  }

}
# PUBLIC
# ZONE
module "route53_zone" {
  source = "../../modules/route53/zone"

  public_zone = {
    name    = var.env.domains.public
    comment = "Public domain for ${var.env.domains.public}"
  }

}
# CONTENTREPOS EFS
module "route53_record_contentrepos" {
  source = "../../modules/route53/record"
  record = {
    zone_id = var.env.zone_ids.private
    name    = "contentrepos.efs.int.${var.env.names.short}"
    type    = "A"
    ttl     = "300"
    records = var.env.efs_ips
  }
}
# WORDPRESS EFS
module "route53_record_wordpress" {
  source = "../../modules/route53/record"
  record = {
    zone_id = var.env.zone_ids.private
    name    = "wordpress.efs.int.${var.env.names.short}"
    type    = "A"
    ttl     = "300"
    records = var.env.efs_ips
  }
}
