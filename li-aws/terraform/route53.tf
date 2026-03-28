# INTERNAL LOADBALANCER
module "route53_record_alb_int" {
  source = "../modules/route53/record"
  record = {
    zone_id = var.env.zone_ids.private
    name    = "alb.int.${var.env.names.short}"
    type    = "CNAME"
    ttl     = "300"
    records = [module.alb_int.dns_name]
  }
}
# FE APPSERVER NETWORK LOADBALANCER ADDRESS
module "route53_record_nlb_app" {
  source = "../modules/route53/record"
  record = {
    zone_id = var.env.zone_ids.private
    name    = "nlb.int.${var.env.names.short}"
    type    = "CNAME"
    ttl     = "300"
    records = [module.nlb.dns_name]
  }
}
# CONTENT VIEWER
module "route53_record_contentviewer" {
  source = "../modules/route53/record"
  record = {
    zone_id = var.env.zone_ids.public
    name    = "contentviewer.${var.env.domains.public}"
    type    = "CNAME"
    ttl     = "300"
    records = [module.alb_int.dns_name]
  }
}
# SOLR
module "route53_record_solr" {
  source = "../modules/route53/record"
  record = {
    zone_id = var.env.zone_ids.public
    name    = "solr.${var.env.domains.public}"
    type    = "CNAME"
    ttl     = "300"
    records = [module.alb_int.dns_name]
  }
}
# BE SOLR INT
module "route53_record_solr_int" {
  source = "../modules/route53/record"
  record = {
    zone_id = var.env.zone_ids.private
    name    = "solr.${var.env.domains.private}"
    type    = "CNAME"
    ttl     = "300"
    records = [module.alb_int.dns_name]
  }
}
# FILES
module "route53_record_files_int" {
  source = "../modules/route53/record"
  record = {
    zone_id = var.env.zone_ids.public
    name    = "files.${var.env.domains.public}"
    type    = "CNAME"
    ttl     = "300"
    records = [module.alb_int.dns_name]
  }
}
# WWW1
module "route53_record_www_1" {
  source = "../modules/route53/record"
  record = {
    zone_id = var.env.zone_ids.public
    name    = "www1.${var.env.domains.public}"
    type    = "CNAME"
    ttl     = "300"
    records = [module.alb_int.dns_name]
  }
}
# WWW2
module "route53_record_www_2" {
  source = "../modules/route53/record"
  record = {
    zone_id = var.env.zone_ids.public
    name    = "www2.${var.env.domains.public}"
    type    = "CNAME"
    ttl     = "300"
    records = [module.alb_int.dns_name]
  }
}

