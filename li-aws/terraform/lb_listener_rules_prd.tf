# .NL DOMAIN REDIRECTS
resource "aws_lb_listener_rule" "legalintellgence_nl" {
  listener_arn = module.alb_listener_https.arn
  priority     = 6

  action {
    type = "redirect"
    redirect {
      host        = "www.legalintelligence.com"
      status_code = "HTTP_301"
    }
  }

  condition {
    host_header {
      values = ["*legalintelligence.nl", "*taxintelligence.nl", "*publicintelligence.nl"]
    }
  }
}
# OWNCLOUD
resource "aws_lb_listener_rule" "files_host_header_prd" {
  listener_arn = module.alb_listener_https.arn
  priority     = 11

  action {
    type             = "forward"
    target_group_arn = module.tg_owncloud.target_group_arn
  }

  condition {
    host_header {
      values = ["${var.env.domains.files}"]
    }
  }
}

# PING FEDERATE
resource "aws_lb_listener_rule" "ping_federate_prd" {
  listener_arn = module.alb_listener_https.arn
  priority     = 19

  action {
    type             = "forward"
    target_group_arn = module.tg_ping_federate.target_group_arn
  }

  condition {
    host_header {
      values = ["pf.legalintelligence.com"]
    }
  }

}
# FE DEPLOYMENT
resource "aws_lb_listener_rule" "www_p03_host_header_app01" {
  listener_arn = "arn:aws:elasticloadbalancing:eu-west-1:174092344161:listener/app/alb-int/6d846e524afe8655/20c2aa4e9170e833"
  priority     = 20

  action {
    type             = "forward"
    target_group_arn = "arn:aws:elasticloadbalancing:eu-west-1:174092344161:targetgroup/TG-FE-APP-API-9100-P01/d0d48c6825de707c"
  }

  condition {
    host_header {
      values = ["www-p03.legalintelligence.com"]
    }
  }
}

resource "aws_lb_listener_rule" "www_p03_host_header_app01_app_services" {
  listener_arn = "arn:aws:elasticloadbalancing:eu-west-1:174092344161:listener/app/alb-int/6d846e524afe8655/dad4c7a0c0157300"
  priority     = 21

  action {
    type             = "forward"
    target_group_arn = "arn:aws:elasticloadbalancing:eu-west-1:174092344161:targetgroup/TG-FE-APP-SERVICES-9901-P01/88e4ca9ae2e29ee7"
  }

  condition {
    host_header {
      values = ["www-p03.legalintelligence.com"]
    }
  }
}

resource "aws_lb_listener_rule" "api_p03_host_header_app01" {
  listener_arn = "arn:aws:elasticloadbalancing:eu-west-1:174092344161:listener/app/alb-int/6d846e524afe8655/20c2aa4e9170e833"
  priority     = 22

  action {
    type             = "forward"
    target_group_arn = "arn:aws:elasticloadbalancing:eu-west-1:174092344161:targetgroup/TG-FE-APP-API-9100-P01/d0d48c6825de707c"
  }

  condition {
    host_header {
      values = ["api-p03.legalintelligence.com"]
    }
  }
}

resource "aws_lb_listener_rule" "api_p03_host_header_app01_app_services" {
  listener_arn = "arn:aws:elasticloadbalancing:eu-west-1:174092344161:listener/app/alb-int/6d846e524afe8655/dad4c7a0c0157300"
  priority     = 23

  action {
    type             = "forward"
    target_group_arn = "arn:aws:elasticloadbalancing:eu-west-1:174092344161:targetgroup/TG-FE-APP-SERVICES-9901-P01/88e4ca9ae2e29ee7"
  }

  condition {
    host_header {
      values = ["api-p03.legalintelligence.com"]
    }
  }
}

# P04
resource "aws_lb_listener_rule" "www_p04_host_header_app02" {
  listener_arn = "arn:aws:elasticloadbalancing:eu-west-1:174092344161:listener/app/alb-int/6d846e524afe8655/20c2aa4e9170e833"
  priority     = 24

  action {
    type             = "forward"
    target_group_arn = "arn:aws:elasticloadbalancing:eu-west-1:174092344161:targetgroup/TG-FE-APP-API-9100-P02/afee96482d1fa9e6"
  }

  condition {
    host_header {
      values = ["www-p04.legalintelligence.com"]
    }
  }
}

resource "aws_lb_listener_rule" "www_p04_host_header_app02_app_services" {
  listener_arn = "arn:aws:elasticloadbalancing:eu-west-1:174092344161:listener/app/alb-int/6d846e524afe8655/dad4c7a0c0157300"
  priority     = 25

  action {
    type             = "forward"
    target_group_arn = "arn:aws:elasticloadbalancing:eu-west-1:174092344161:targetgroup/TG-FE-APP-SERVICES-9901-P02/eb0530760a5e3928"
  }

  condition {
    host_header {
      values = ["www-p04.legalintelligence.com"]
    }
  }
}

resource "aws_lb_listener_rule" "api_p04_host_header_app02" {
  listener_arn = "arn:aws:elasticloadbalancing:eu-west-1:174092344161:listener/app/alb-int/6d846e524afe8655/20c2aa4e9170e833"
  priority     = 26

  action {
    type             = "forward"
    target_group_arn = "arn:aws:elasticloadbalancing:eu-west-1:174092344161:targetgroup/TG-FE-APP-API-9100-P02/afee96482d1fa9e6"
  }

  condition {
    host_header {
      values = ["api-p04.legalintelligence.com"]
    }
  }
}

resource "aws_lb_listener_rule" "api_p04_host_header_app02_app_services" {
  listener_arn = "arn:aws:elasticloadbalancing:eu-west-1:174092344161:listener/app/alb-int/6d846e524afe8655/dad4c7a0c0157300"
  priority     = 27

  action {
    type             = "forward"
    target_group_arn = "arn:aws:elasticloadbalancing:eu-west-1:174092344161:targetgroup/TG-FE-APP-SERVICES-9901-P02/eb0530760a5e3928"
  }

  condition {
    host_header {
      values = ["api-p04.legalintelligence.com"]
    }
  }
}

resource "aws_lb_listener_rule" "www_p03_host_header" {
  listener_arn = module.alb_listener_https.arn
  priority     = 14

  action {
    type             = "forward"
    target_group_arn = "arn:aws:elasticloadbalancing:eu-west-1:174092344161:targetgroup/TG-WWW-P01/db1bbf61bf152471"
  }

  condition {
    host_header {
      values = ["www-p03.legalintelligence.com"]
    }
  }
}

resource "aws_lb_listener_rule" "api_p03_host_header" {
  listener_arn = module.alb_listener_https.arn
  priority     = 15

  action {
    type             = "forward"
    target_group_arn = "arn:aws:elasticloadbalancing:eu-west-1:174092344161:targetgroup/TG-WWW-P01/db1bbf61bf152471"
  }

  condition {
    host_header {
      values = ["api-p03.legalintelligence.com"]
    }
  }
}

resource "aws_lb_listener_rule" "www_p04_host_header" {
  listener_arn = module.alb_listener_https.arn
  priority     = 16

  action {
    type             = "forward"
    target_group_arn = "arn:aws:elasticloadbalancing:eu-west-1:174092344161:targetgroup/TG-WWW-P02/f343d63e010778d3"
  }

  condition {
    host_header {
      values = ["www-p04.legalintelligence.com"]
    }
  }
}

resource "aws_lb_listener_rule" "api_p04_host_header" {
  listener_arn = module.alb_listener_https.arn
  priority     = 17

  action {
    type             = "forward"
    target_group_arn = "arn:aws:elasticloadbalancing:eu-west-1:174092344161:targetgroup/TG-WWW-P02/f343d63e010778d3"
  }

  condition {
    host_header {
      values = ["api-p04.legalintelligence.com"]
    }
  }
}
