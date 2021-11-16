using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ODSForms.Objects
{
    public class ODSException: Exception
    {
        private string _controller = "";
        private string _action = "";
        private string _publicMessage;
        private string _stack;
        private string _type = "500";
        private string _returnController = "Home";
        private string _returnAction = "Index";
        private string _returnUrl = "Index";

        public ODSException() { }

        public ODSException(string message)
        : base(message)
        {
        }

        public ODSException(string message, string publicMessage)
        : base(message)
        {
            _publicMessage = publicMessage;
        }

        public ODSException(Exception original, string publicMessage)
        : base(original.Message,original.InnerException)
        {
            _publicMessage = publicMessage;
        }

        public ODSException(Exception original)
       : base(original.Message, original.InnerException)
        {
            this._stack = original.StackTrace;
        }

        public override string StackTrace
        {
            get
            {
                return this._stack;
            }
        }

        public ODSException(string message, string publicMessage, string Controller, string Action, string ReturnController, string ReturnAction, string Type)
        : base(message)
        {
            _publicMessage = publicMessage;
            _controller= Controller;
            _action= Action;
            _type = Type;
            _returnController = ReturnController;
            _returnAction = ReturnAction;
        }



        public string Controller {
            get { return _controller; }
            set { _controller = value; }
        }
        public string Action
        {
            get { return _action; }
            set { _action = value; }
        }
        public string PublicMessage
        {
            get { return _publicMessage; }
            set { _publicMessage = value; }
        }
        public string Stack
        {
            get { return _stack; }
            set { _stack = value; }
        }


        public string Type
        {
            get { return _type; }
            set { _type = value; }
        }
        public string ReturnController
        {
            get { return _returnController; }
            set { _returnController = value; }
        }
        public string ReturnAction
        {
            get { return _returnAction; }
            set { _returnAction = value; }
        }
        public string ReturnURL
        {
            get { return _returnUrl; }
            set { _returnUrl = value; }
        }
    }
}