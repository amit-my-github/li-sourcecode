$servers = "AIENEPRDLIWEB01","AIENEPRDLIWEB02","AIENEPRDLIAPP01","AIENEPRDLIAPP02","AIENEPRDLIAPP03"

foreach ($server in $servers)
{
  $a = Test-ComputerSecureChannel
    echo $a
 if  (!$a)
 { 
  Get-ADComputer -Identity $server -Properties PasswordLastSet
  
 }
}