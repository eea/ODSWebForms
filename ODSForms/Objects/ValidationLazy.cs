using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ODSForms.Objects
{
    public class ValidationLazy : Controller
    {
        // GET: ValidationLazy
        private string substance;
        //private bool
        private string sectionTitle;
        private string errLevel;
        private string message;
        private string errCode;
        private string useType;
        private string quantity;
        private string correctQuantity;
        private string comment;
        private string num;
        private string sourceCountry;
        private string destinationCountry;
        private string customsProcedure;
        private string containment;
        private string alternatives;
        private string table12section;
        private string t12processComment;
        private string subject;
        private int orderInReport;

        public string Message
        {
            get { return message; }
            set { message = value; }
        }

        public string SectionTitle
        {
            get { return sectionTitle; }
            set { sectionTitle = value; }
        }

        public string ErrLevel
        {
            get { return errLevel; }
            set { errLevel = value; }
        }

        public string Substance
        {
            get { return substance; }
            set { substance = value; }
        }
        public string ErrCode
        {
            get { return errCode; }
            set { errCode = value; }
        }
        public string UseType
        {
            get { return useType; }
            set { useType = value; }
        }
        public string Quantity
        {
            get { return quantity; }
            set { quantity = value; }
        }
        public string CorrectQuantity
        {
            get { return correctQuantity; }
            set { correctQuantity = value; }
        }
        public string Comment
        {
            get { return comment; }
            set { comment = value; }
        }
        public string Num
        {
            get { return num; }
            set { num = value; }
        }

        public string SourceCountry
        {
            get { return sourceCountry; }
            set { sourceCountry = value; }
        }

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set { destinationCountry = value; }
        }

        public string CustomsProcedure
        {
            get { return customsProcedure; }
            set { customsProcedure = value; }
        }

        public string Containment
        {
            get { return containment; }
            set { containment = value; }
        }

        public string Alternatives
        {
            get { return alternatives; }
            set { alternatives = value; }
        }

        public string Table12Section
        {
            get { return table12section; }
            set { table12section = value; }
        }

        public string T12processComment
        {
            get { return t12processComment; }
            set { t12processComment = value; }
        }

        public string Subject
        {
            get { return subject; }
            set { subject = value; }
        }

        public int OrderInReport
        {
            get { return orderInReport; }
            set { orderInReport = value; }
        }
    }
}
