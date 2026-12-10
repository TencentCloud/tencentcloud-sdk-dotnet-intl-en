/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Mdl.V20200326.Models
{
    using System.Collections.Generic;

    public class SubtitleFontConf : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Line spacing.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LineSpacing")]
        public ulong? LineSpacing{ get; set; }

        /// <summary>
        /// Margin.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Margins")]
        public ulong? Margins{ get; set; }

        /// <summary>
        /// Number of rows.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Lines")]
        public ulong? Lines{ get; set; }

        /// <summary>
        /// Number of characters per line.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CharactersPerLine")]
        public ulong? CharactersPerLine{ get; set; }

        /// <summary>
        /// Original font    Heiti: simhei.ttf    Song Typeface: simsun.ttc    Huakang Diamond Black (Dynacw Diamond Black): hkjgh.ttf    Helvetica: helvetica.ttf; Needs to be set in Source or Source+Target mode.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceTextFont")]
        public string SourceTextFont{ get; set; }

        /// <summary>
        /// Font color, represented by 6 characters in hexadecimal RGB.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TextColor")]
        public string TextColor{ get; set; }

        /// <summary>
        /// Background color, represented by 6 characters in hexadecimal RGB.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackgroundColor")]
        public string BackgroundColor{ get; set; }

        /// <summary>
        /// Background opacity. A number from 0 to 100.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackgroundAlpha")]
        public ulong? BackgroundAlpha{ get; set; }

        /// <summary>
        /// Preview the copywriting.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreviewContent")]
        public string PreviewContent{ get; set; }

        /// <summary>
        /// Preview window height.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreviewWindowHeight")]
        public ulong? PreviewWindowHeight{ get; set; }

        /// <summary>
        /// Preview window width.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreviewWindowWidth")]
        public ulong? PreviewWindowWidth{ get; set; }

        /// <summary>
        /// Font for the target language. The enumeration value is the same as SourceTextFont. Case-sensitive language support for fonts. TextColor needs to be set in Target or Source+Target mode.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TranslatedTextFont")]
        public string TranslatedTextFont{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LineSpacing", this.LineSpacing);
            this.SetParamSimple(map, prefix + "Margins", this.Margins);
            this.SetParamSimple(map, prefix + "Lines", this.Lines);
            this.SetParamSimple(map, prefix + "CharactersPerLine", this.CharactersPerLine);
            this.SetParamSimple(map, prefix + "SourceTextFont", this.SourceTextFont);
            this.SetParamSimple(map, prefix + "TextColor", this.TextColor);
            this.SetParamSimple(map, prefix + "BackgroundColor", this.BackgroundColor);
            this.SetParamSimple(map, prefix + "BackgroundAlpha", this.BackgroundAlpha);
            this.SetParamSimple(map, prefix + "PreviewContent", this.PreviewContent);
            this.SetParamSimple(map, prefix + "PreviewWindowHeight", this.PreviewWindowHeight);
            this.SetParamSimple(map, prefix + "PreviewWindowWidth", this.PreviewWindowWidth);
            this.SetParamSimple(map, prefix + "TranslatedTextFont", this.TranslatedTextFont);
        }
    }
}

