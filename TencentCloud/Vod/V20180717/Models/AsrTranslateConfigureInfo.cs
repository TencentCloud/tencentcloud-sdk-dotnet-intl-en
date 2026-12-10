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

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class AsrTranslateConfigureInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Task switch for speech translation recognition. Available values:
        /// <li>ON: enabled</li>
        /// <li>OFF: disable.</li><font color=red>Note:</font> The voice translation recognition task itself will return ASR full text recognition results. To avoid duplicate charges, enabling voice translation recognition and ASR full text recognition feature items simultaneously is forbidden.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Switch")]
        public string Switch{ get; set; }

        /// <summary>
        /// Media source language. This parameter is required when Switch is ON. Value range:
        /// <li>zh: Chinese;</li>
        /// <li>en: English;</li>
        /// <li>ja: Japanese;</li>
        /// <li>ko: Korean;</li>
        /// <li>vi: Vietnamese;</li>
        /// <li>ms: Malay;</li>
        /// <li>th: Thai;</li>
        /// <li>pt: Portuguese;</li>
        /// <li>tr: Turkish;</li>
        /// <li>ar: Arabic;</li>
        /// <li>es: Spanish;</li>
        /// <li>hi: Hindi;</li>
        /// <li>fr: French.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcLanguage")]
        public string SrcLanguage{ get; set; }

        /// <summary>
        /// Translation target language. This parameter is valid when Switch is ON.
        /// If this parameter is not specified or an empty string is entered, it means that only full text recognition is performed without translation. The billing item is the same as that of full text recognition in AsrFullTextConfigure.
        /// Otherwise, the parameter value range is divided into the following cases:
        /// When SrcLanguage is zh (Chinese), value range:
        /// <li>en: English;</li>
        /// <li>ja: Japanese;</li>
        /// <li>ko: Korean;</li>
        /// <li>fr: French;</li>
        /// <li>es: Spanish;</li>
        /// <li>it: Italian;</li>
        /// <li>de: German;</li>
        /// <li>tr: Turkish;</li>
        /// <li>ru: Russian;</li>
        /// <li>pt: Portuguese;</li>
        /// <li>vi: Vietnamese;</li>
        /// <li>id: Indonesian;</li>
        /// <li>th: Thai;</li>
        /// <li>ms: Malay.</li>
        /// When SrcLanguage is en, value range:
        /// <li>zh: Chinese;</li>
        /// <li>ja: Japanese;</li>
        /// <li>ko: Korean;</li>
        /// <li>fr: French;</li>
        /// <li>es: Spanish;</li>
        /// <li>it: Italian;</li>
        /// <li>de: German;</li>
        /// <li>tr: Turkish;</li>
        /// <li>ru: Russian;</li>
        /// <li>pt: Portuguese;</li>
        /// <li>vi: Vietnamese;</li>
        /// <li>id: Indonesian;</li>
        /// <li>th: Thai;</li>
        /// <li>ms: Malay;</li>
        /// <li>ar: Arabic;</li>
        /// <li>hi: Hindi.</li>
        /// When SrcLanguage is ja (Japanese), value range:
        /// <li>zh: Chinese;</li>
        /// <li>en: English;</li>
        /// <li>ko: Korean.</li>
        /// When `SrcLanguage` is `ko` (Korean), the value range is:
        /// <li>zh: Chinese;</li>
        /// <li>en: English;</li>
        /// <li>ja: Japanese.</li>
        /// When SrcLanguage is vi (Vietnamese), ms (Malay), or th (Thai), the value range is:
        /// <li>zh: Chinese;</li>
        /// <li>en: English.</li>
        /// When SrcLanguage is pt (Portuguese), value range:
        /// <li>zh: Chinese;</li>
        /// <li>en: English;</li>
        /// <li>fr: French;</li>
        /// <li>es: Spanish;</li>
        /// <li>it: Italian;</li>
        /// <li>de: German;</li>
        /// <li>tr: Turkish;</li>
        /// <li>ru: Russian.</li>
        /// When SrcLanguage is tr (Turkish), the value ranges from...to...
        /// <li>zh: Chinese;</li>
        /// <li>en: English;</li>
        /// <li>fr: French;</li>
        /// <li>es: Spanish;</li>
        /// <li>it: Italian;</li>
        /// <li>de: German;</li>
        /// <li>ru: Russian;</li>
        /// <li>pt: Portuguese.</li>
        /// When SrcLanguage is es (Spanish), value range:
        /// <li>zh: Chinese;</li>
        /// <li>en: English;</li>
        /// <li>fr: French;</li>
        /// <li>it: Italian;</li>
        /// <li>de: German;</li>
        /// <li>tr: Turkish;</li>
        /// <li>ru: Russian;</li>
        /// <li>pt: Portuguese.</li>
        /// When SrcLanguage is ar (Arabic) or hi (Hindi), value range:
        /// <li>en: English.</li>
        /// When SrcLanguage is fr (French), value range:
        /// <li>zh: Chinese;</li>
        /// <li>en: English;</li>
        /// <li>es: Spanish;</li>
        /// <li>it: Italian;</li>
        /// <li>de: German;</li>
        /// <li>tr: Turkish;</li>
        /// <li>ru: Russian;</li>
        /// <li>pt: Portuguese.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DstLanguage")]
        public string DstLanguage{ get; set; }

        /// <summary>
        /// Generated subtitle file format list. Leaving it empty or as an empty array means no subtitle file will be generated. Valid values:
        /// <li>vtt: Generate a WebVTT subtitle file;</li>
        /// <li>srt: generate SRT subtitle file.</li><font color=red>Note:</font> VOD media asset information only supports adding vtt subtitles. Therefore, when and only when SubtitleFormats includes vtt, VOD will add the generated subtitles to media assets.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitleFormats")]
        public string[] SubtitleFormats{ get; set; }

        /// <summary>
        /// Specify subtitle name. Length limited to 64 characters. This value will be used for player display. If left blank, VOD will automatically generate it.
        /// <font color=red>Note:</font> This field is valid only when SubtitleFormats includes vtt.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitleName")]
        public string SubtitleName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Switch", this.Switch);
            this.SetParamSimple(map, prefix + "SrcLanguage", this.SrcLanguage);
            this.SetParamSimple(map, prefix + "DstLanguage", this.DstLanguage);
            this.SetParamArraySimple(map, prefix + "SubtitleFormats.", this.SubtitleFormats);
            this.SetParamSimple(map, prefix + "SubtitleName", this.SubtitleName);
        }
    }
}

