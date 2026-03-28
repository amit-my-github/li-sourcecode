# WWW.COM
resource "aws_lb_listener_certificate" "www" {
  listener_arn    = module.alb_listener_https.arn
  certificate_arn = "arn:aws:acm:eu-west-1:174092344161:certificate/34b3fe65-dbc4-452e-bb63-ec98e6867ff0"
}
# WWW.NL
resource "aws_lb_listener_certificate" "www_nl" {
  listener_arn    = module.alb_listener_https.arn
  certificate_arn = "arn:aws:acm:eu-west-1:174092344161:certificate/6c2f205e-9a1f-4860-9d23-574c2734bab0"
}

# API
resource "aws_lb_listener_certificate" "api" {
  listener_arn    = module.alb_listener_https.arn
  certificate_arn = "arn:aws:acm:eu-west-1:174092344161:certificate/665c0424-3105-4bad-bf25-315e4472554a"
}

# FILES
resource "aws_lb_listener_certificate" "files" {
  listener_arn    = module.alb_listener_https.arn
  certificate_arn = "arn:aws:acm:eu-west-1:174092344161:certificate/63ba5d44-8708-4753-9edc-bd02a9a4c122"
}

# PING FEDERATE
resource "aws_lb_listener_certificate" "ping_federate_prd" {
  listener_arn    = module.alb_listener_https.arn
  certificate_arn = "arn:aws:acm:eu-west-1:174092344161:certificate/4563461a-cdaa-4b99-b691-4689dec37296"
}

# TAXINTELLIGENCE.NL
resource "aws_lb_listener_certificate" "taxintelligence_nl" {
  listener_arn    = module.alb_listener_https.arn
  certificate_arn = "arn:aws:acm:eu-west-1:174092344161:certificate/ea276ce6-4681-49c7-b7fd-65f68ad9c9d9"
}

# PUBLICINTELLIGENCE.NL
resource "aws_lb_listener_certificate" "publicintelligence_nl" {
  listener_arn    = module.alb_listener_https.arn
  certificate_arn = "arn:aws:acm:eu-west-1:174092344161:certificate/7046fadb-13e0-4434-87dd-09359dd13739"
}
