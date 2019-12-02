using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ODSForms.Objects
{
    
    public class Rol
    {
        private int _id = 0;
        private string _name = "";
        private bool _selected = false;
        private List<int> _tables = new List<int>();

        public int Id
        {
            get
            {
                return _id;
            }

            set
            {
                _id = value;
            }
        }

        public string Name
        {
            get
            {
                return _name;
            }

            set
            {
                _name = value;
            }
        }

        public bool Selected
        {
            get
            {
                return _selected;
            }

            set
            {
                _selected = value;
            }
        }

        public List<int> Tables
        {
            get
            {
                return _tables;
            }

            set
            {
                _tables = value;
            }
        }
    }
}