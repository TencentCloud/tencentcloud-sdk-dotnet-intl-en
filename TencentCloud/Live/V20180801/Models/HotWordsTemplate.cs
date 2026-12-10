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

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class HotWordsTemplate : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Template ID. This parameter is not required when calling CreateHotWordsTemplate.<br>This parameter is required when calling ModifyHotWordsTemplate.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public long? TemplateId{ get; set; }

        /// <summary>
        /// <p>Template name. This parameter is required when calling CreateHotWordsTemplate.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Hot words and weights, separated by commas.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WordList")]
        public string WordList{ get; set; }

        /// <summary>
        /// <p>Creation time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>Update time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>Lexicon type. hotword: hot words; term: terminology lexicon.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>Terminology library id. This parameter is valid only when type is term.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TermBase")]
        public string TermBase{ get; set; }

        /// <summary>
        /// <p>Valid for terminology. Source language.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }

        /// <summary>
        /// <p>Valid for terminology. Target language.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Target")]
        public string Target{ get; set; }

        /// <summary>
        /// <p>Valid for terminology. Indicates whether it is bidirectional.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reversible")]
        public bool? Reversible{ get; set; }

        /// <summary>
        /// <p>Valid for terminology. Term pair.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TermPhrase")]
        public TermPhrase[] TermPhrase{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "WordList", this.WordList);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "TermBase", this.TermBase);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "Target", this.Target);
            this.SetParamSimple(map, prefix + "Reversible", this.Reversible);
            this.SetParamArrayObj(map, prefix + "TermPhrase.", this.TermPhrase);
        }
    }
}

