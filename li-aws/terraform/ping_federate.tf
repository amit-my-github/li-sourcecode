# DYNAMODB
# resource "aws_dynamodb_table" "pf_authentication_session_group" {
#   name           = "pf-AuthenticationSessionGroup"
#   read_capacity  = 10
#   write_capacity = 5
#   hash_key       = "SessionGroupId"
#   table_class    = "STANDARD"

#   attribute {
#     name = "SessionGroupId"
#     type = "S"
#   }

#   attribute {
#     name = "HashedSessionId"
#     type = "S"
#   }

#   ttl {
#     attribute_name = "ExpiryTime"
#     enabled        = true
#   }

#   global_secondary_index {
#     name               = "PingFederateAuthenticationSessionHashedSessionId-index"
#     write_capacity     = 5
#     read_capacity      = 10
#     hash_key           = "HashedSessionId"
#     projection_type    = "INCLUDE"
#     non_key_attributes = ["SessionGroupId"]
#   }

#   tags = {
#     Name        = "pf_authentication_session_group"
#     Environment = var.env.names.short
#   }
# }

# resource "aws_dynamodb_table" "pf_authentication_session_userid" {
#   name           = "pf-AuthenticationSessionUserId"
#   read_capacity  = 10
#   write_capacity = 5
#   hash_key       = "UserId"
#   range_key      = "SessionGroupId"
#   table_class    = "STANDARD"

#   attribute {
#     name = "UserId"
#     type = "S"
#   }

#   attribute {
#     name = "SessionGroupId"
#     type = "S"
#   }

#   ttl {
#     attribute_name = "ExpiryTime"
#     enabled        = true
#   }

#   global_secondary_index {
#     name               = "pf-AuthenticationSessionUserIdGroupId-index"
#     write_capacity     = 5
#     read_capacity      = 10
#     hash_key           = "SessionGroupId"
#     projection_type    = "INCLUDE"
#     non_key_attributes = ["UserId"]
#   }

#   tags = {
#     Name        = "pf_authentication_session_userid"
#     Environment = var.env.names.short
#   }
# }

# PING FEDERATE ADMIN
resource "aws_lb_listener_rule" "ping_federate_app" {
  listener_arn = module.alb_int_listener_https.arn
  priority     = 24

  action {
    type             = "forward"
    target_group_arn = module.tg_ping_federate_app.target_group_arn
  }

  condition {
    host_header {
      values = ["${var.env.domains.ping_federate_app}"]
    }
  }

}

resource "aws_lb_listener_rule" "ping_federate_app_redirect" {
  listener_arn = module.alb_int_listener_https.arn
  priority     = 23

  action {
    type = "redirect"

    redirect {
      path        = "/pingfederate/app"
      status_code = "HTTP_302"
    }

  }

  condition {
    host_header {
      values = ["${var.env.domains.ping_federate_app}"]
    }
  }

  condition {
    path_pattern {
      values = ["/"]
    }
  }
}

module "tls_cert_ping_federate_app" {
  source = "../modules/certificates"

  certificate = {
    domain_name       = var.env.domains.ping_federate_app
    validation_method = "DNS"
    zone_id           = var.env.zone_ids.public
    environment       = var.env.names.short
  }
}

resource "aws_lb_listener_certificate" "ping_federate_app" {
  listener_arn    = module.alb_int_listener_https.arn
  certificate_arn = module.tls_cert_ping_federate_app.certificate_arn
}

module "tls_cert_ping_federate" {
  source = "../modules/certificates"

  certificate = {
    domain_name       = var.env.domains.ping_federate
    validation_method = "DNS"
    zone_id           = var.env.zone_ids.public
    environment       = var.env.names.short
  }
}

resource "aws_lb_listener_certificate" "ping_federate" {
  listener_arn    = module.alb_listener_https.arn
  certificate_arn = module.tls_cert_ping_federate.certificate_arn
}

module "route53_record_ping_federate_app" {
  source = "../modules/route53/record"
  record = {
    zone_id = var.env.zone_ids.public
    name    = var.env.domains.ping_federate_app
    type    = "CNAME"
    ttl     = "300"
    records = [module.alb_int.dns_name]
  }
}

module "route53_record_ping_federate" {
  source = "../modules/route53/record"
  record = {
    zone_id = var.env.zone_ids.public
    name    = var.env.domains.ping_federate
    type    = "CNAME"
    ttl     = "300"
    records = [module.alb.dns_name]
  }
}

