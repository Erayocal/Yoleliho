using System;
using System.Text.RegularExpressions; // Regex için

[System.Serializable]
public class CardData
{
    public int id;
    public string lang_name;
    public string lang_code;
    public string word; // Türkçe kelime
    public int word_card_group_id;
    public string target_lang_code;
    public string target_lang_name;
    public string target_word; // İngilizce kelime
    public string target_word_sound;
    public string word_image;
    public string word_sound;
    public int is_active;
    public int rank;
    public int score;
    public int set_no;
    public string description; // İngilizce örnek cümle
    public string description_translated; // Türkçe örnek cümle
    public string card_image_en; // İngilizce kart resmi
    public string card_image_tr; // Türkçe kart resmi
    public string card_bg;
    public string word_image_png;
    public string word_image_svg;
    public string card_color_hex;
    public WordCardGroup word_card_group;
}

[System.Serializable]
public class WordCardGroup
{
    public string name;
    public string target_name;
    public int set_no;
}