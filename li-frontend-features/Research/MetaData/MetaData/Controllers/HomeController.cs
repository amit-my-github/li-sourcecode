using MetaData.Models;
using MetaData.Models.Google;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using System.Xml;

namespace MetaData.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Index(Book bookdetails)
        {
            Book Detais = new Book();
            if (!string.IsNullOrWhiteSpace(bookdetails.isbn))
            {
                WebClient client = new WebClient();
                var json = client.DownloadString("https://www.googleapis.com/books/v1/volumes?q=isbn:" + bookdetails.isbn + "");
                var serializer = new JavaScriptSerializer();
                Application application = (new JavaScriptSerializer()).Deserialize<Application>(json);
                if (application.items != null)
                {
                    if (!(application.items.Count > 0))
                    {
                        ViewBag.NotFoud = "No Record found";
                    }
                    else
                    {
                        Detais.Application = application;
                    }
                }
                XmlDocument doc = new XmlDocument();
                string url = @"http://classify.oclc.org/classify2/Classify?isbn=" + bookdetails.isbn + "&summary=true";
                doc.Load(url);
                doc.Save(Server.MapPath(@"~\test.xml"));
                if (System.IO.File.Exists(Server.MapPath(@"~\test.xml")))
                {
                    List<Metadata> bookData = new List<Metadata>();
                    XmlDataDocument xmldoc = new XmlDataDocument();
                    XmlNodeList xmlnode;
                    int i = 0;
                    int j = 0;
                    string str = null;
                    FileStream fs = new FileStream(Server.MapPath(@"~\test.xml"), FileMode.Open, FileAccess.Read);
                    xmldoc.Load(fs);
                    XmlNodeList singleNode = null;
                    xmlnode = xmldoc.GetElementsByTagName("works");
                    if (xmlnode.Count == 0)
                    {
                        singleNode = xmldoc.GetElementsByTagName("work");
                    }
                    if (!(xmlnode.Count > 0))
                    {
                        ViewBag.NotFoud = "No Record found";
                    }
                    if (singleNode != null && singleNode.Count > 0)
                    {
                        for (i = 0; i <= singleNode.Count - 1; i++)
                        {

                            Metadata data = new Metadata();
                            if (singleNode[i].Attributes != null && singleNode[i].Attributes["author"] != null)
                            {
                                data.author = singleNode[i].Attributes["author"].Value;
                            }
                            if (singleNode[i].Attributes != null && singleNode[i].Attributes["editions"] != null)
                            {
                                data.editions = singleNode[i].Attributes["editions"].Value;
                            }
                            if (singleNode[i].Attributes != null && singleNode[i].Attributes["format"] != null)
                            {
                                data.format = singleNode[i].Attributes["format"].Value;
                            }
                            if (singleNode[i].Attributes != null && singleNode[i].Attributes["holdings"] != null)
                            {
                                data.holdings = singleNode[i].Attributes["holdings"].Value;
                            }
                            if (singleNode[i].Attributes != null && singleNode[i].Attributes["hyr"] != null)
                            {
                                data.hyr = singleNode[i].Attributes["hyr"].Value;
                            }
                            if (singleNode[i].Attributes != null && singleNode[i].Attributes["itemtype"] != null)
                            {
                                data.itemtype = singleNode[i].Attributes["itemtype"].Value;
                            }
                            if (singleNode[i].Attributes != null && singleNode[i].Attributes["lyr"] != null)
                            {
                                data.lyr = singleNode[i].Attributes["lyr"].Value;
                            }
                            if (singleNode[i].Attributes != null && singleNode[i].Attributes["owi"] != null)
                            {
                                data.owi = singleNode[i].Attributes["owi"].Value;
                            }
                            if (singleNode[i].Attributes != null && singleNode[i].Attributes["schemes"] != null)
                            {
                                data.schemes = singleNode[i].Attributes["schemes"].Value;
                            }
                            if (singleNode[i].Attributes != null && singleNode[i].Attributes["title"] != null)
                            {
                                data.title = singleNode[i].Attributes["title"].Value;
                            }
                            if (singleNode[i].Attributes != null && singleNode[i].Attributes["wi"] != null)
                            {
                                data.wi = singleNode[i].Attributes["wi"].Value;
                            }
                            bookData.Add(data);
                        }
                    }
                    else
                    {
                        for (i = 0; i <= xmlnode.Count - 1; i++)
                        {
                            for (j = 0; j < xmlnode[i].ChildNodes.Count; j++)
                            {
                                Metadata data = new Metadata();
                                if (xmlnode[i].ChildNodes[j].Attributes != null && xmlnode[i].ChildNodes[j].Attributes["author"] != null)
                                {
                                    data.author = xmlnode[i].ChildNodes[j].Attributes["author"].Value;
                                }
                                if (xmlnode[i].ChildNodes[j].Attributes != null && xmlnode[i].ChildNodes[j].Attributes["editions"] != null)
                                {
                                    data.editions = xmlnode[i].ChildNodes[j].Attributes["editions"].Value;
                                }
                                if (xmlnode[i].ChildNodes[j].Attributes != null && xmlnode[i].ChildNodes[j].Attributes["format"] != null)
                                {
                                    data.format = xmlnode[i].ChildNodes[j].Attributes["format"].Value;
                                }
                                if (xmlnode[i].ChildNodes[j].Attributes != null && xmlnode[i].ChildNodes[j].Attributes["holdings"] != null)
                                {
                                    data.holdings = xmlnode[i].ChildNodes[j].Attributes["holdings"].Value;
                                }
                                if (xmlnode[i].ChildNodes[j].Attributes != null && xmlnode[i].ChildNodes[j].Attributes["hyr"] != null)
                                {
                                    data.hyr = xmlnode[i].ChildNodes[j].Attributes["hyr"].Value;
                                }
                                if (xmlnode[i].ChildNodes[j].Attributes != null && xmlnode[i].ChildNodes[j].Attributes["itemtype"] != null)
                                {
                                    data.itemtype = xmlnode[i].ChildNodes[j].Attributes["itemtype"].Value;
                                }
                                if (xmlnode[i].ChildNodes[j].Attributes != null && xmlnode[i].ChildNodes[j].Attributes["lyr"] != null)
                                {
                                    data.lyr = xmlnode[i].ChildNodes[j].Attributes["lyr"].Value;
                                }
                                if (xmlnode[i].ChildNodes[j].Attributes != null && xmlnode[i].ChildNodes[j].Attributes["owi"] != null)
                                {
                                    data.owi = xmlnode[i].ChildNodes[j].Attributes["owi"].Value;
                                }
                                if (xmlnode[i].ChildNodes[j].Attributes != null && xmlnode[i].ChildNodes[j].Attributes["schemes"] != null)
                                {
                                    data.schemes = xmlnode[i].ChildNodes[j].Attributes["schemes"].Value;
                                }
                                if (xmlnode[i].ChildNodes[j].Attributes != null && xmlnode[i].ChildNodes[j].Attributes["title"] != null)
                                {
                                    data.title = xmlnode[i].ChildNodes[j].Attributes["title"].Value;
                                }
                                if (xmlnode[i].ChildNodes[j].Attributes != null && xmlnode[i].ChildNodes[j].Attributes["wi"] != null)
                                {
                                    data.wi = xmlnode[i].ChildNodes[j].Attributes["wi"].Value;
                                }
                                bookData.Add(data);
                            }
                        }
                    }
                    Detais.BookDetails = bookData;
                    if (System.IO.File.Exists(Server.MapPath(@"~\test.xml")))
                    {
                        fs.Close();
                        fs.Dispose();
                        System.IO.File.Delete(Server.MapPath(@"~\test.xml"));
                    }
                }
                
            }
            else
            {
                ViewBag.Validation = "Please input the ISBN";
            }

            return View(Detais);
        }
    }
}