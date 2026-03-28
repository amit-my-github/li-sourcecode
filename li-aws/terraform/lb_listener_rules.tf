#
# PING FEDERATE
resource "aws_lb_listener_rule" "ping_federate" {
  listener_arn = module.alb_listener_https.arn
  priority     = 15

  action {
    type             = "forward"
    target_group_arn = module.tg_ping_federate.target_group_arn
  }

  condition {
    host_header {
      values = ["${var.env.domains.ping_federate}"]
    }
  }

}
#
# REDIRECT TO HTTPS
resource "aws_lb_listener_rule" "return_403" {
  listener_arn = module.alb_listener_http.arn
  priority     = 16

  action {
    type = "fixed-response"

    fixed_response {
      content_type = "text/plain"
      message_body = "403 Forbidden use HTTPS"
      status_code  = "403"
    }
  }

  condition {
    host_header {
      values = ["api.${var.env.domains.public}"]
    }
  }
}

resource "aws_lb_listener_rule" "api_host_header" {
  listener_arn = module.alb_listener_https.arn
  priority     = 17

  action {
    type             = "forward"
    target_group_arn = module.tg_fe_api_http.target_group_arn
  }

  condition {
    host_header {
      values = ["${var.env.domains.api}"]
    }
  }

}
# OWNCLOUD
resource "aws_lb_listener_rule" "files_host_header" {
  listener_arn = module.alb_int_listener_https.arn
  priority     = 18

  action {
    type             = "forward"
    target_group_arn = module.tg_owncloud_int.target_group_arn
  }

  condition {
    host_header {
      values = ["${var.env.domains.files_int}"]
    }
  }

}

# resource "aws_lb_listener_rule" "fe_wordpress_wp_login" {
#   listener_arn = module.alb_listener_https.arn
#   priority     = 19

#   action {
#     type = "fixed-response"

#     fixed_response {
#       content_type = "text/plain"
#       message_body = "Access Denied."
#       status_code  = "403"
#     }
#   }

#   condition {
#     path_pattern {
#       values = ["/nl/*login*"]
#     }
#   }

# }

resource "aws_lb_listener_rule" "fe_wordpress_nl_path" {
  listener_arn = module.alb_listener_https.arn
  priority     = 18
  action {
    type             = "forward"
    target_group_arn = module.tg_fe_cms_http.target_group_arn
  }

  condition {
    path_pattern {
      values = ["/nl/*"]
    }
  }

}

resource "aws_lb_listener_rule" "fe_wordpress_nl" {
  listener_arn = module.alb_listener_https.arn
  priority     = 20
  action {
    type             = "forward"
    target_group_arn = module.tg_fe_cms_http.target_group_arn
  }

  condition {
    path_pattern {
      values = ["/nl"]
    }
  }
}

# ABONNEMENTEN
resource "aws_lb_listener_rule" "abonnementen" {
  listener_arn = module.alb_listener_https.arn
  priority     = 60

  action {
    type = "redirect"
    redirect {
      path        = "/nl/abonnementen/"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/abonnementen/"]
    }
  }
}
# PROEF_ABONNEMENT
resource "aws_lb_listener_rule" "proef_abonnement" {
  listener_arn = module.alb_listener_https.arn
  priority     = 62

  action {
    type = "redirect"
    redirect {
      path        = "/nl/proef-abonnement/"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/proef-abonnement/"]
    }
  }
}


# HANDLEIDINGEN
resource "aws_lb_listener_rule" "handleidingen" {
  listener_arn = module.alb_listener_https.arn
  priority     = 64

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/handleidingen/*"]
    }
  }
}

# EVEN VOORSTELLEN
resource "aws_lb_listener_rule" "even_voorstellen" {
  listener_arn = module.alb_listener_https.arn
  priority     = 66

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/even-voorstellen*"]
    }
  }
}

# NIEUWS
resource "aws_lb_listener_rule" "nieuws" {
  listener_arn = module.alb_listener_https.arn
  priority     = 68

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/nieuws/*"]
    }
  }
}
# KLANTEN
resource "aws_lb_listener_rule" "klanten" {
  listener_arn = module.alb_listener_https.arn
  priority     = 70

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/klanten/*"]
    }
  }
}


# PRODUCT-UPDATE
resource "aws_lb_listener_rule" "product_update" {
  listener_arn = module.alb_listener_https.arn
  priority     = 72

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/product-update/*"]
    }
  }
}

# DIGITALISERING
resource "aws_lb_listener_rule" "digitalisering" {
  listener_arn = module.alb_listener_https.arn
  priority     = 74

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/digitalisering/*"]
    }
  }
}

# EVENTS
resource "aws_lb_listener_rule" "events" {
  listener_arn = module.alb_listener_https.arn
  priority     = 76

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/events/*"]
    }
  }
}

# LEGAL-INTELLIGENCE
resource "aws_lb_listener_rule" "legal_intelligence" {
  listener_arn = module.alb_listener_https.arn
  priority     = 78

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/legal-intelligence/*"]
    }
  }
}

# PUBLIC-INTELLIGENCE
resource "aws_lb_listener_rule" "public_intelligence" {
  listener_arn = module.alb_listener_https.arn
  priority     = 80

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/public-intelligence/*"]
    }
  }
}

# BLOG
resource "aws_lb_listener_rule" "blog" {
  listener_arn = module.alb_listener_https.arn
  priority     = 82

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/blog/*"]
    }
  }
}


# REST
resource "aws_lb_listener_rule" "algemene_voorwaarden_privacy_statement" {
  listener_arn = module.alb_listener_https.arn
  priority     = 90

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/algemene-voorwaarden-privacy-statement/*"]
    }
  }
}

resource "aws_lb_listener_rule" "bedankt_offerte" {
  listener_arn = module.alb_listener_https.arn
  priority     = 91

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/bedankt-offerte/*"]
    }
  }
}

resource "aws_lb_listener_rule" "bedanktpagina_proefabo" {
  listener_arn = module.alb_listener_https.arn
  priority     = 92

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/bedanktpagina_proefabo/*"]
    }
  }
}

resource "aws_lb_listener_rule" "bedanktpagina_li_catalog" {
  listener_arn = module.alb_listener_https.arn
  priority     = 93

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/bedanktpagina-li-catalog/*"]
    }
  }
}

resource "aws_lb_listener_rule" "bedanktpagina_li_library" {
  listener_arn = module.alb_listener_https.arn
  priority     = 94

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/bedanktpagina-li-library/*"]
    }
  }
}

resource "aws_lb_listener_rule" "bevestiging_afmelden_li_library" {
  listener_arn = module.alb_listener_https.arn
  priority     = 95

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/bevestiging-afmelden-li-library/*"]
    }
  }
}

resource "aws_lb_listener_rule" "contact" {
  listener_arn = module.alb_listener_https.arn
  priority     = 97

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/contact/*"]
    }
  }
}

resource "aws_lb_listener_rule" "cookiebeleid" {
  listener_arn = module.alb_listener_https.arn
  priority     = 98

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/cookiebeleid/*"]
    }
  }
}

resource "aws_lb_listener_rule" "features_altijd_up_to_date" {
  listener_arn = module.alb_listener_https.arn
  priority     = 99

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/features/altijd-up-to-date/*"]
    }
  }
}

resource "aws_lb_listener_rule" "features_een_platform" {
  listener_arn = module.alb_listener_https.arn
  priority     = 100

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/features/een-platform/*"]
    }
  }
}

resource "aws_lb_listener_rule" "features_slim_zoeken" {
  listener_arn = module.alb_listener_https.arn
  priority     = 109

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/features/slim-zoeken/*"]
    }
  }
}

resource "aws_lb_listener_rule" "highlights_van_public_intelligence_factsheet" {
  listener_arn = module.alb_listener_https.arn
  priority     = 101

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/highlights-van-public-intelligence-factsheet/*"]
    }
  }
}

resource "aws_lb_listener_rule" "koppelingen" {
  listener_arn = module.alb_listener_https.arn
  priority     = 102

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/koppelingen/*"]
    }
  }
}

resource "aws_lb_listener_rule" "koppelingen_bibis" {
  listener_arn = module.alb_listener_https.arn
  priority     = 103

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/koppelingen/bibis/*"]
    }
  }
}

resource "aws_lb_listener_rule" "legal_intelligence_online_trainingen" {
  listener_arn = module.alb_listener_https.arn
  priority     = 104

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/legal-intelligence-online-trainingen/*"]
    }
  }
}

resource "aws_lb_listener_rule" "li_catalog_factsheet_aanvragen" {
  listener_arn = module.alb_listener_https.arn
  priority     = 105

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/li-catalog-factsheet-aanvragen/*"]
    }
  }
}

resource "aws_lb_listener_rule" "li_library_factsheet_aanvragen" {
  listener_arn = module.alb_listener_https.arn
  priority     = 106

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/li-library-factsheet-aanvragen/*"]
    }
  }
}

resource "aws_lb_listener_rule" "lp_li_catalog" {
  listener_arn = module.alb_listener_https.arn
  priority     = 107

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/lp-li-catalog/*"]
    }
  }
}

resource "aws_lb_listener_rule" "lp_li_library" {
  listener_arn = module.alb_listener_https.arn
  priority     = 108

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/lp-li-library/*"]
    }
  }
}

resource "aws_lb_listener_rule" "offerte_aanvragen" {
  listener_arn = module.alb_listener_https.arn
  priority     = 110

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/offerte-aanvragen/*"]
    }
  }
}

resource "aws_lb_listener_rule" "onze_klanten" {
  listener_arn = module.alb_listener_https.arn
  priority     = 111

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/onze-klanten/*"]
    }
  }
}

resource "aws_lb_listener_rule" "over_ons" {
  listener_arn = module.alb_listener_https.arn
  priority     = 112

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/over-ons/*"]
    }
  }
}

resource "aws_lb_listener_rule" "publieke_sector" {
  listener_arn = module.alb_listener_https.arn
  priority     = 114

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/publieke-sector/*"]
    }
  }
}

resource "aws_lb_listener_rule" "studenten" {
  listener_arn = module.alb_listener_https.arn
  priority     = 115

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/studenten/*"]
    }
  }
}

resource "aws_lb_listener_rule" "tax" {
  listener_arn = module.alb_listener_https.arn
  priority     = 116

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/tax/*"]
    }
  }
}

resource "aws_lb_listener_rule" "voor_de_rijksoverheid" {
  listener_arn = module.alb_listener_https.arn
  priority     = 117

  action {
    type = "redirect"
    redirect {
      path        = "/nl/#{path}"
      status_code = "HTTP_301"
    }
  }

  condition {
    path_pattern {
      values = ["/voor-de-rijksoverheid/*"]
    }
  }
}
