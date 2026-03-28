resource "aws_globalaccelerator_accelerator" "li-globalaccelerator" {
  name            = "li-globalaccelerator-${var.env.names.short}"
  ip_address_type = "IPV4"
  enabled         = true

  attributes {
    flow_logs_enabled   = false
    flow_logs_s3_bucket = "li-${var.env.names.short}-global-acc-logs"
    flow_logs_s3_prefix = "flow-logs/"
  }

  lifecycle {
    prevent_destroy = true
  }

}

resource "aws_globalaccelerator_listener" "ga_listener_https" {
  accelerator_arn = aws_globalaccelerator_accelerator.li-globalaccelerator.id
  protocol        = "TCP"

  port_range {
    from_port = 443
    to_port   = 443
  }
}

resource "aws_globalaccelerator_endpoint_group" "li_accelerator_endpoint_https" {
  listener_arn = aws_globalaccelerator_listener.ga_listener_https.id

  endpoint_configuration {
    endpoint_id                    = module.alb.arn
    client_ip_preservation_enabled = true
    weight                         = 100
  }
}

resource "aws_globalaccelerator_listener" "ga_listener_http" {
  accelerator_arn = aws_globalaccelerator_accelerator.li-globalaccelerator.id
  protocol        = "TCP"

  port_range {
    from_port = 80
    to_port   = 80
  }
}

resource "aws_globalaccelerator_endpoint_group" "li_accelerator_endpoint_http" {
  listener_arn = aws_globalaccelerator_listener.ga_listener_http.id

  endpoint_configuration {
    endpoint_id                    = module.alb.arn
    client_ip_preservation_enabled = true
    weight                         = 100
  }
}

# WEB
module "route53_record_web" {
  source = "../modules/route53/record"
  record = {
    zone_id = var.env.zone_ids.public
    name    = var.env.domains.web
    type    = "CNAME"
    ttl     = "300"
    records = [aws_globalaccelerator_accelerator.li-globalaccelerator.dns_name]
  }
}
