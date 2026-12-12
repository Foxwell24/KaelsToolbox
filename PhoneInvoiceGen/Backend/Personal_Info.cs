using System;
using System.Collections.Generic;
using System.Text;
using static PhoneInvoiceGen.Backend.Personal_Info;

namespace PhoneInvoiceGen.Backend;

public record Personal_Info(FullName name, ContactInfo contact, FullAddress address)
{
    public required FullName Name { get; set; } = name;
    public required ContactInfo Contact { get; set; } = contact;
    public required FullAddress Address { get; set; } = address;

    public record FullName(string firstName, string lastName, string? middleName = null, string? title = null)
    {

        public string? Title = title, MiddleName = middleName;
        public required string FirstName = firstName, LastName = lastName;

        internal string GetFullName()
        {
            string fullName = string.Empty;

            if (Title is not null) fullName += $"{Title} ";
            fullName += $"{FirstName} ";
            if (MiddleName is not null) fullName += $"{MiddleName} ";
            fullName += $"{LastName}";

            return fullName;
        }
    }
    public record ContactInfo
    {
        /// <summary>
        /// do not use, use <see cref="GetContact"/>
        /// </summary>
        public string? _email, _phone;

        public ContactInfo(string? email = null, string? phone = null)
        {
            if (email is null && phone is null) throw new Exception("ContactInfo cannot have both _email and _phone null, one must be used");

            this._email = email;
            this._phone = phone;
        }

        public (string contactType, string value)[] GetContact()
        {
            (string contactType, string value)[] values = [];

            if (_email is not null) values = [.. values, ("_email", _email)];
            if (_phone is not null) values = [.. values, ("_phone", _phone)];

            return values;
        }
        public string GetContactFormatted()
        {
            string formatted = string.Empty;
            var contacts = GetContact();

            for (int i = 0; i < contacts.Length; i++)
            {
                formatted += $"{contacts[i].contactType} : {contacts[i].value}";

                if (i + 1 < contacts.Length) formatted += $" | ";
            }

            return formatted;
        }
    }
    public record FullAddress(string streetNameAndNumber, string city, string state, string postcode)
    {
        public required string StreetNameAndNumber = streetNameAndNumber, City = city, State = state, Postcode = postcode;
    }
}

public record PaymentDetails
{
    public required string ABN, AccName, BSB, ACC;
    public required bool HasGST;
}

public interface IReturnT
{
    T? TryGet<T>();
}