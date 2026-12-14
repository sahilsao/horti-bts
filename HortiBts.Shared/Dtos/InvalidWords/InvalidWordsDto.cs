using System;

namespace HortiBts.Shared.Dtos.InvalidWords;

public class InvalidWordsDto
{
    public int Id { get; set; } // id
    public string? InvalidWords { get; set; } // invalid_words
    public string? ValidWords { get; set; } // valid_words
    public string? WordType { get; set; } // word_type
}
