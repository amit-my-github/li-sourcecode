module "tls_cert_rankanalyzer" {
  source = "../modules/certificates"

  certificate = {
    domain_name       = "rankanalyzer.${var.env.domains.public}"
    validation_method = "DNS"
    zone_id           = var.env.zone_ids.public
    environment       = var.env.names.short
  }
}

resource "aws_lb_listener_certificate" "rankanalyzer" {
  listener_arn    = module.alb_listener_https.arn
  certificate_arn = module.tls_cert_rankanalyzer.certificate_arn
}

module "route53_record_rankanalyzer" {
  source = "../modules/route53/record"
  record = {
    zone_id = var.env.zone_ids.public
    name    = "rankanalyzer.${var.env.domains.public}"
    type    = "CNAME"
    ttl     = "300"
    records = [module.alb.dns_name]
  }
}

module "sg_rankanalyzer" {
  source = "../modules/security-groups"

  security_group = {
    vpc_id      = var.env.vpc_id
    name        = "SG_RANKANALYZER"
    tag_name    = "SG_RANKANALYZER"
    description = "Rankanalyzer DXG server IP"
    Environment = var.env.names.full
  }
}

resource "aws_lb_listener_rule" "rankanalyzer" {
  listener_arn = module.alb_listener_https.arn
  priority     = 120

  action {
    type             = "forward"
    target_group_arn = module.alb_be_solr_nintec.target_group_arn
  }

  condition {
    host_header {
      values = ["rankanalyzer.${var.env.domains.public}"]
    }
  }

}
