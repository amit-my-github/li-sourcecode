# ROUTE 53
# EXTERNAL DOMAIN (LB)
module "route53_record_api" {
  source = "../../modules/route53/record"
  record = {
    zone_id = var.instance.dns_zones.public
    name    = "api.${var.instance.env.domains.public}"
    type    = "CNAME"
    ttl     = "300"
    records = [var.instance.alb.dns_name]
  }

}
