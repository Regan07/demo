
  Update InvoiceSetting Set DefaultPaymentTerm = 10 where Id != 0 and (DefaultPaymentTerm is null OR DefaultPaymentTerm = 0)