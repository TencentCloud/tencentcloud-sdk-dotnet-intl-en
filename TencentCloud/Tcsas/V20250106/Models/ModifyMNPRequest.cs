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

namespace TencentCloud.Tcsas.V20250106.Models
{
    using System.Collections.Generic;

    public class ModifyMNPRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Mini program category.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPType")]
        public string MNPType{ get; set; }

        /// <summary>
        /// <p>Mini program name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPName")]
        public string MNPName{ get; set; }

        /// <summary>
        /// <p>Mini program introduction.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPIntro")]
        public string MNPIntro{ get; set; }

        /// <summary>
        /// <p>Mini program description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPDesc")]
        public string MNPDesc{ get; set; }

        /// <summary>
        /// <p>Mini program appid.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPId")]
        public string MNPId{ get; set; }

        /// <summary>
        /// <p>Platform ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlatformId")]
        public string PlatformId{ get; set; }

        /// <summary>
        /// <p>Mini program icon.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPIcon")]
        public string MNPIcon{ get; set; }

        /// <summary>
        /// <p>Mini program name and introduction in multiple languages.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("I18nList")]
        public MNPI18NSyncDto[] I18nList{ get; set; }

        /// <summary>
        /// <p>Age rating information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgeRatings")]
        public AgeRatingItemReq[] AgeRatings{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MNPType", this.MNPType);
            this.SetParamSimple(map, prefix + "MNPName", this.MNPName);
            this.SetParamSimple(map, prefix + "MNPIntro", this.MNPIntro);
            this.SetParamSimple(map, prefix + "MNPDesc", this.MNPDesc);
            this.SetParamSimple(map, prefix + "MNPId", this.MNPId);
            this.SetParamSimple(map, prefix + "PlatformId", this.PlatformId);
            this.SetParamSimple(map, prefix + "MNPIcon", this.MNPIcon);
            this.SetParamArrayObj(map, prefix + "I18nList.", this.I18nList);
            this.SetParamArrayObj(map, prefix + "AgeRatings.", this.AgeRatings);
        }
    }
}

