# TLS
module "tls_cert_contentviewer_servers" {
  source = "../../modules/certificates"
  count  = var.instance.count

  certificate = {
    domain_name       = "contentviewer${count.index + 1}.${var.instance.env.domains.public}"
    validation_method = "DNS"
    zone_id           = var.instance.dns_zones.public
    environment       = var.instance.env.names.short
  }
}
resource "aws_lb_listener_certificate" "contentviewer_servers" {
  count = var.instance.count

  listener_arn    = var.instance.listener_https.arn
  certificate_arn = module.tls_cert_contentviewer_servers[count.index].certificate_arn
}
