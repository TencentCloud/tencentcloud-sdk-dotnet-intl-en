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

namespace TencentCloud.Ocr.V20181119.Models
{
    using System.Collections.Generic;

    public class MLIDPassportOCRResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Parsed passport ID extracted from the MRZ (Machine-Readable Zone) of passport
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public string ID{ get; set; }

        /// <summary>
        /// Parsed full name extracted from the MRZ (Machine-Readable Zone) of passport
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Parsed date of birth extracted from the MRZ (Machine-Readable Zone) of passport
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DateOfBirth")]
        public string DateOfBirth{ get; set; }

        /// <summary>
        /// Parsed gender extracted from the MRZ (Machine-Readable Zone) of passport
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sex")]
        public string Sex{ get; set; }

        /// <summary>
        /// Parsed expiry date extracted from the MRZ (Machine-Readable Zone) of passport
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DateOfExpiration")]
        public string DateOfExpiration{ get; set; }

        /// <summary>
        /// Parsed issuing country extracted from the MRZ (Machine-Readable Zone) of passport
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IssuingCountry")]
        public string IssuingCountry{ get; set; }

        /// <summary>
        /// Parsed country-region code extracted from the MRZ (Machine-Readable Zone) of passport
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nationality")]
        public string Nationality{ get; set; }

        /// <summary>
        /// This field is deprecated and will always return an empty array. Usage is not recommended.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Warn")]
        [System.Obsolete]
        public long?[] Warn{ get; set; }

        /// <summary>
        /// Base64-encoded identity photo
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Image")]
        public string Image{ get; set; }

        /// <summary>
        /// This field is deprecated and will always return "1". Usage is not recommended.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvancedInfo")]
        [System.Obsolete]
        public string AdvancedInfo{ get; set; }

        /// <summary>
        /// Parsed MRZ line 1 raw sequence extracted from the MRZ (Machine-Readable Zone) of passport
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CodeSet")]
        public string CodeSet{ get; set; }

        /// <summary>
        /// Parsed MRZ line 2 raw sequence extracted from the MRZ (Machine-Readable Zone) of passport
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CodeCrc")]
        public string CodeCrc{ get; set; }

        /// <summary>
        /// Parsed surname extracted from the MRZ (Machine-Readable Zone) of passport
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Surname")]
        public string Surname{ get; set; }

        /// <summary>
        /// Parsed given name extracted from the MRZ (Machine-Readable Zone) of passport
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GivenName")]
        public string GivenName{ get; set; }

        /// <summary>
        /// Parsed document type extracted from the MRZ (Machine-Readable Zone) of passport
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Document content in the visual zone
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PassportRecognizeInfos")]
        public PassportRecognizeInfos PassportRecognizeInfos{ get; set; }

        /// <summary>
        /// Card Warning Information
        /// 
        /// -9101 Alarm for covered certificate
        /// -9102 Alarm for photocopied certificate
        /// -9103 Alarm for photographed certificate
        /// -9104 Alarm for PS certificate
        /// -9107 Alarm for reflective certificate
        /// -9108 Alarm for blurry certificate 
        /// -9109 This capability is not enabled. Please contact customer support to activate the alert service.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WarnCardInfos")]
        public long?[] WarnCardInfos{ get; set; }

        /// <summary>
        /// The number of cards detected in the input image.(Currently supported only in ap-bangkok region)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CardCount")]
        public long? CardCount{ get; set; }

        /// <summary>
        /// Whether the passport information is complete.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsComplete")]
        public bool? IsComplete{ get; set; }

        /// <summary>
        /// The unique request ID, generated by the server, will be returned for every request (if the request fails to reach the server for other reasons, the request will not obtain a RequestId). RequestId is required for locating a problem.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "DateOfBirth", this.DateOfBirth);
            this.SetParamSimple(map, prefix + "Sex", this.Sex);
            this.SetParamSimple(map, prefix + "DateOfExpiration", this.DateOfExpiration);
            this.SetParamSimple(map, prefix + "IssuingCountry", this.IssuingCountry);
            this.SetParamSimple(map, prefix + "Nationality", this.Nationality);
            this.SetParamArraySimple(map, prefix + "Warn.", this.Warn);
            this.SetParamSimple(map, prefix + "Image", this.Image);
            this.SetParamSimple(map, prefix + "AdvancedInfo", this.AdvancedInfo);
            this.SetParamSimple(map, prefix + "CodeSet", this.CodeSet);
            this.SetParamSimple(map, prefix + "CodeCrc", this.CodeCrc);
            this.SetParamSimple(map, prefix + "Surname", this.Surname);
            this.SetParamSimple(map, prefix + "GivenName", this.GivenName);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamObj(map, prefix + "PassportRecognizeInfos.", this.PassportRecognizeInfos);
            this.SetParamArraySimple(map, prefix + "WarnCardInfos.", this.WarnCardInfos);
            this.SetParamSimple(map, prefix + "CardCount", this.CardCount);
            this.SetParamSimple(map, prefix + "IsComplete", this.IsComplete);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

