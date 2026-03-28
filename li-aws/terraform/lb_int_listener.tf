module "alb_int_listener_http" {
  source = "../modules/lb/application/listener/type/redirect"
  listener = {
    target_group_arn  = module.alb_int_default_target_group.target_group_arn
    load_balancer_arn = module.alb_int.arn
    port              = 80
    protocol          = "HTTP"

    redirect = {
      port        = 443
      protocol    = "HTTPS"
      status_code = "HTTP_301"
    }

  }
}

module "alb_int_listener_https" {
  source = "../modules/lb/application/listener/secure"

  listener = {
    target_group_arn  = module.alb_int_default_target_group.target_group_arn
    load_balancer_arn = module.alb_int.arn
    port              = 443
    protocol          = "HTTPS"
    certificate_arn   = module.tls_cert_web.certificate_arn
    ssl_policy        = var.env.alb_int.ssl_policy
  }
}

