using full_project_banck_web.data;
using full_project_banck_web.Models;
using full_project_banck_web.rebostry.base1;
using fullprojectbanckweb.Migrations;
using Microsoft.AspNetCore.Mvc;
using full_project_banck_web.Controllers;
using System.Runtime.Intrinsics.X86;

namespace full_project_banck_web.rebostry
{
    public class data_helber<T> : Idatahelbercs<T> where T : class
    {

        private readonly appdbcontext _db;
        public  HomeController _hom;

        public data_helber(appdbcontext db)
        {
            _db = db;
            //_hom = hom;
        }


        //enum enpermission
        //{
        //    allaccess = -1, showclint = 1, Addnewclint = 2,
        //    Deleteclint = 4, updateclint = 8,
        //    findclint = 16, transsion = 32, ManageUsers = 64
        //};




        //private int sumpermssion()
        //{

        //}




        public void add(T accunt)
        {
            _db.Add(accunt);
            _db.SaveChanges();

        }

        public string checkaccunt()
        {
           return _db.user.Select(x=>x.accuntnumber).First();
        }

        public void Edite(T accunt)
        {
            _db.Update(accunt);
            _db.SaveChanges();
        }

        public T findbyid(int? id)
        {

            return _db.Set<T>().Find(id);

        }

       
       

       

        public IEnumerable<T> getviwe()
        {
            return (_db.Set<T>().ToList());

        }



        public IEnumerable<T> geterrormasege()
        {
            return (_db.Set<T>().ToList());

        }

        public void remove(T accunt)
        {

            _db.Remove(accunt);
            _db.SaveChanges();

        }

     

        void Idatahelbercs<T>.diboset(int id,double accunt)
        {
            users tolis = _db.user.Where(x => x.id == id).FirstOrDefault();
            users balens = tolis;
            tolis.balens += Convert.ToInt32(accunt);
            _db.Update(tolis);
            _db.SaveChanges();
        }







        //[HttpPost]

        void Idatahelbercs<T>.withdrwo(int id, double accunt)
        {
            users tolis = _db.user.Where(x => x.id == id).FirstOrDefault();
            users balens = tolis;
            tolis.balens -= Convert.ToInt32(accunt);
            _db.Update(tolis);
            _db.SaveChanges();
        }





       
        public int sum_permstion(Models.accunt creat)
        {
            int sum = 0;


            if ( creat.Acsess_all == "y")
            {
                sum += -1;
            }
            if (creat.showe_clint == "y")
                {
                    sum += 1;
                }
                if (creat.add_new_clint == "y")
                {
                    sum += 2;
                }
                 if (creat.delete_clint == "y")
                {
                    sum += 4;
                }
                 if (creat.update_clint == "y")
                {
                    sum += 8;
                }
                 if (creat.transaction == "y")
                {
                    sum += 16;
                }
                 if (creat.mange_user == "y")
                {
                    sum += 32;
                }
               



            return sum;

        }



        public bool parshel_shoese(int permstion,Models.accunt ac)
        {




            if (ac.permission == -1)
            {
                return true;
            }
            if ((permstion & ac.permission) == permstion)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void delete(int del)
        {
            var find=findbyid(del);
            _db.Remove(find);
            _db.SaveChanges();
        }

        public double transaction_mony_doler(int doler,int select,int transact)
        {
            if(transact==1)
            {
                if (select==4)
                {
                  double trancet = doler * select;
                        return trancet; 
                }


                else if (select == 610)
                {
                       double trancet = doler / select;
                       return trancet;
                }
                else if (select == 2336)
                {
                    double trancet = doler / 4;
                    return trancet;
                }

            }


            else if (transact == 2)
            {
                if (select == 4)
                {
                    double trancet = doler * 610;
                    return trancet;
                }


                else if (select == 610)
                {
                    double trancet = doler * select;
                    return trancet;
                }
                else if (select == 2336)
                {
                    double trancet = doler * select;
                    return trancet;
                }

            }
            else if (transact == 3)
            {
                if (select == 4)
                {
                    double trancet = doler * select;
                    return trancet;
                }

                if (select == 610)
                {
                    double trancet = doler / 2336;
                    return trancet;
                }


                else if (select == 2336)
                {
                    double trancet = doler / select ;
                    return trancet;
                }

            }


          

            return 0; 
            



        }
    }
}
