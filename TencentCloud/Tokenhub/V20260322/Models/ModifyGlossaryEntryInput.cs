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

namespace TencentCloud.Tokenhub.V20260322.Models
{
    using System.Collections.Generic;

    public class ModifyGlossaryEntryInput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Term entry ID. You can obtain it through the DescribeGlossaryEntries API.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EntryId")]
        public string EntryId{ get; set; }

        /// <summary>
        /// Terminology of the source language. Maximum length: 1000 characters. If not specified, it remains unchanged.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceTerm")]
        public string SourceTerm{ get; set; }

        /// <summary>
        /// Terminology of the target language. Maximum length: 1000 characters. If not passed, it remains unchanged.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetTerm")]
        public string TargetTerm{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EntryId", this.EntryId);
            this.SetParamSimple(map, prefix + "SourceTerm", this.SourceTerm);
            this.SetParamSimple(map, prefix + "TargetTerm", this.TargetTerm);
        }
    }
}

