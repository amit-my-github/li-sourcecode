# CERTIFICATES
module "tls_cert_web" {
  source = "../modules/certificates"

  certificate = {
    domain_name       = "${var.env.domains.web}"
    validation_method = "DNS"
    zone_id           = var.env.zone_ids.public
    environment       = var.env.names.short
  }
}

# OWNCLOUD/FILES
module "tls_cert_files" {
  source = "../modules/certificates"

  certificate = {
    domain_name       = "files.${var.env.domains.public}"
    validation_method = "DNS"
    zone_id           = var.env.zone_ids.public
    environment       = var.env.names.short
  }
}
resource "aws_lb_listener_certificate" "files_prd" {
  listener_arn    = module.alb_int_listener_https.arn
  certificate_arn = module.tls_cert_files.certificate_arn
}
#
# SOLR
module "tls_cert_solr" {
  source = "../modules/certificates"

  certificate = {
    domain_name       = "solr.${var.env.domains.public}"
    validation_method = "DNS"
    zone_id           = var.env.zone_ids.public
    environment       = var.env.names.short
  }
}
resource "aws_lb_listener_certificate" "solr" {
  listener_arn    = module.alb_int_listener_https.arn
  certificate_arn = module.tls_cert_solr.certificate_arn
}
#
# CONTENTVIEWER
module "tls_cert_contentviewer" {
  source = "../modules/certificates"

  certificate = {
    domain_name       = "contentviewer.${var.env.domains.public}"
    validation_method = "DNS"
    zone_id           = var.env.zone_ids.public
    environment       = var.env.names.short
  }
}
resource "aws_lb_listener_certificate" "contentviewer" {
  listener_arn    = module.alb_int_listener_https.arn
  certificate_arn = module.tls_cert_contentviewer.certificate_arn
}
#
# API
module "tls_cert_fe_api" {
  source = "../modules/certificates"

  certificate = {
    domain_name       = "api.${var.env.domains.public}"
    validation_method = "DNS"
    zone_id           = var.env.zone_ids.public
    environment       = var.env.names.short
  }
}
resource "aws_lb_listener_certificate" "fe_api" {
  listener_arn    = local.alb_listener_https.arn
  certificate_arn = module.tls_cert_fe_api.certificate_arn
}


