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

    public class Speakers : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Unique character ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpeakerId")]
        public string SpeakerId{ get; set; }

        /// <summary>
        /// <p>Bound voice ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoiceId")]
        public string VoiceId{ get; set; }

        /// <summary>
        /// <p>Gender: male/female. Default: male.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gender")]
        public string Gender{ get; set; }

        /// <summary>
        /// <p>Age segment: child/teenager/youth/middle_aged/senior. Default: youth.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgeGroup")]
        public string AgeGroup{ get; set; }

        /// <summary>
        /// <p>Character description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Glossary of character names.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NameTerms")]
        public TermBase[] NameTerms{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SpeakerId", this.SpeakerId);
            this.SetParamSimple(map, prefix + "VoiceId", this.VoiceId);
            this.SetParamSimple(map, prefix + "Gender", this.Gender);
            this.SetParamSimple(map, prefix + "AgeGroup", this.AgeGroup);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamArrayObj(map, prefix + "NameTerms.", this.NameTerms);
        }
    }
}

