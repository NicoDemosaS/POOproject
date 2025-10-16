using System;
using System.Diagnostics.CodeAnalysis;

namespace ProjetoNulidade.Models
{
    public class Passport
    {
        [DisallowNull]
        public string Number { get; private set; } = string.Empty;

        [NotNull]
        public Person Owner { get; }

        public Passport(string number, [NotNull] Person owner)
        {
            if (string.IsNullOrWhiteSpace(number))
                throw new ArgumentException("Número do passaporte inválido.");
            Number = number;
            Owner = owner ?? throw new ArgumentNullException(nameof(owner));
        }
    }
}
