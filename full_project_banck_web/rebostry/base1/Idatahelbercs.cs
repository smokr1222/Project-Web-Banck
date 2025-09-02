using full_project_banck_web.Models;

namespace full_project_banck_web.rebostry.base1
{
    public interface Idatahelbercs<T> where T : class
    {

        IEnumerable<T> getviwe();

        T findbyid(int? id);

        void add(T accunt);
        void remove(T accunt);
        void Edite(T accunt);

        void delete(int del);


        void diboset(int id,double accunt);


        void withdrwo(int id, double accunt);


        string checkaccunt();

        //bool parshel_shoese(int permstion);



        int sum_permstion(accunt creat);



        IEnumerable<T> geterrormasege();

        bool parshel_shoese(int permstion,accunt ac);


        public double transaction_mony_doler(int doler,int select,int transact);


    }
}
