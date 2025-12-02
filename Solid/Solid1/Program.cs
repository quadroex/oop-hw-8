using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solid1_Fixed
{
    //Який принцип S.O.L.I.D. порушено? Виправте!
    //Порушено Single Responsibility Principle, Клас Order не повинен займатися ще й відображенням та збереженням даних
    class Item
    {

    }

    class Order
    {
        private List<Item> itemList;

        internal List<Item> ItemList
        {
            get
            {
                return itemList;
            }

            set
            {
                itemList = value;
            }
        }

        public void CalculateTotalSum() {/*...*/}
        public void GetItems() {/*...*/}
        public void GetItemCount() {/*...*/}
        public void AddItem(Item item) {/*...*/}
        public void DeleteItem(Item item) {/*...*/}
    }

    class OrderPrinter
    {
        public void PrintOrder() {/*...*/}
        public void ShowOrder() {/*...*/}
    }

    class OrderRepository
    {
        public void Save() {/*...*/}
        public void Load() {/*...*/}
        public void Update() {/*...*/}
        public void Delete() {/*...*/}
    }

    class Program
    {
        static void Main()
        {
        }
    }
}
