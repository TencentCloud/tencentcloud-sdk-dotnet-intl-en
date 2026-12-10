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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class SmartSubtitlesResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Task type. Valid values:
        /// - AsrFullTextRecognition: full speech recognition.
        /// - TransTextRecognition: speech translation.
        /// - PureSubtitleTrans: pure subtitle translation.
        /// - OcrFullTextRecognition: text-based subtitle extraction.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Full speech recognition result. When Type is
        /// Valid when AsrFullTextRecognition is set.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AsrFullTextTask")]
        public SmartSubtitleTaskAsrFullTextResult AsrFullTextTask{ get; set; }

        /// <summary>
        /// Translation result. When Type is
        /// 
        /// Valid when set to TransTextRecognition.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransTextTask")]
        public SmartSubtitleTaskTransTextResult TransTextTask{ get; set; }

        /// <summary>
        /// The translation result of the pure subtitle file is returned when the translation type is PureSubtitleTrans.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PureSubtitleTransTask")]
        public PureSubtitleTransResult PureSubtitleTransTask{ get; set; }

        /// <summary>
        /// Text-based subtitle extraction result. This field is valid when the value of Type is
        /// Valid when OcrFullTextRecognition is set.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OcrFullTextTask")]
        public SmartSubtitleTaskFullTextResult OcrFullTextTask{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamObj(map, prefix + "AsrFullTextTask.", this.AsrFullTextTask);
            this.SetParamObj(map, prefix + "TransTextTask.", this.TransTextTask);
            this.SetParamObj(map, prefix + "PureSubtitleTransTask.", this.PureSubtitleTransTask);
            this.SetParamObj(map, prefix + "OcrFullTextTask.", this.OcrFullTextTask);
        }
    }
}

