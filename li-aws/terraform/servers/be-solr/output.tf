output "id" {
  value = join(",", aws_instance.be_solr.*.id)
}
