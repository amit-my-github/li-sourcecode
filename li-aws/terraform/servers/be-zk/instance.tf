# BE_ZK
resource "aws_instance" "be_zk" {
  count = var.instance.count

  ami                    = var.instance.be_zk.ami
  availability_zone      = var.instance.env.availability_zones[count.index]
  iam_instance_profile   = "LI-BE-ZK-${upper(var.instance.env.names.short)}"
  instance_type          = var.instance.be_zk.instance_type
  key_name               = "bastion-${var.instance.env.names.single}"
  subnet_id              = var.instance.env.subnets.bke[count.index]
  vpc_security_group_ids = var.instance.vpc_security_group_ids

  root_block_device {
    delete_on_termination = var.instance.be_zk.delete_on_termination
    encrypted             = true
    tags                  = var.instance.env.tmp_tag_fix
    volume_type           = "gp3"
  }

  tags = {
    aws_env                = var.instance.env.names.short
    be                     = "zk"
    be_zk                  = var.instance.env.names.single
    build_env              = var.instance.env.names.single
    Environment            = var.instance.env.names.full
    li                     = "be"
    li_be                  = var.instance.env.names.single
    li_hostname            = "${var.instance.li_hostname}-${var.instance.env.names.single}0${count.index + 1}"
    map-migrated           = var.instance.be_zk.map_migrated[count.index]
    Name                   = upper("${var.instance.be_zk.hostname}${count.index + 1}")
    OS                     = "linux"
    zk_node                = count.index + 1
    ec2_service_monitoring = "ZLS"
  }

}

resource "null_resource" "be_zk" {
  count = var.instance.count

  depends_on = [
    aws_instance.be_zk
  ]

  triggers = {
    cluster_instance_ids = join(",", aws_instance.be_zk.*.id)
  }

  provisioner "local-exec" {
    command = "ansible-playbook ../../ansible/configure_be_zk.yml --limit=tag_Name_${var.instance.hostname}${count.index + 1}"
    # on_failure = continue
  }

}

resource "aws_route53_record" "be_zk" {
  count   = var.instance.count
  zone_id = var.instance.dns_zones.private
  name    = "${var.instance.li_hostname}-${var.instance.env.names.single}0${count.index + 1}.${var.instance.env.domains.private}"
  type    = "A"
  ttl     = "300"
  records = [aws_instance.be_zk[count.index].private_ip]
}
