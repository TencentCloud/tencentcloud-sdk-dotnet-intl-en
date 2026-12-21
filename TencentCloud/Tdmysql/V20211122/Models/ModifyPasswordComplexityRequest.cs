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

namespace TencentCloud.Tdmysql.V20211122.Models
{
    using System.Collections.Generic;

    public class ModifyPasswordComplexityRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Instance name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>Indicates whether to enable password complexity.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public bool? Enable{ get; set; }

        /// <summary>
        /// <p>Minimum number of uppercase and lowercase characters.</p><p>Valid range: [1, 16].</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MixedCaseCount")]
        public ulong? MixedCaseCount{ get; set; }

        /// <summary>
        /// <p>Minimum number of numeric characters.</p><p>Valid range: [1, 16].</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NumberCount")]
        public ulong? NumberCount{ get; set; }

        /// <summary>
        /// <p>Minimum number of special characters.</p><p>Valid range: [1, 16].</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecialCharCount")]
        public ulong? SpecialCharCount{ get; set; }

        /// <summary>
        /// <p>Minimum password length.</p><p>Valid range: [8, 64].</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Length")]
        public ulong? Length{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamSimple(map, prefix + "MixedCaseCount", this.MixedCaseCount);
            this.SetParamSimple(map, prefix + "NumberCount", this.NumberCount);
            this.SetParamSimple(map, prefix + "SpecialCharCount", this.SpecialCharCount);
            this.SetParamSimple(map, prefix + "Length", this.Length);
        }
    }
}

