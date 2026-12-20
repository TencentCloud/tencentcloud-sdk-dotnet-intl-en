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

    public class ModelSpec : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Tokens processed Per Minute.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TPM")]
        public string TPM{ get; set; }

        /// <summary>
        /// Queries Per Minute.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QPM")]
        public string QPM{ get; set; }

        /// <summary>
        /// Maximum input Token length.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxInputToken")]
        public string MaxInputToken{ get; set; }

        /// <summary>
        /// Maximum output Token length.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxOutputToken")]
        public string MaxOutputToken{ get; set; }

        /// <summary>
        /// Context window length.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContextLength")]
        public string ContextLength{ get; set; }

        /// <summary>
        /// Number of concurrencies.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Concurrency")]
        public string Concurrency{ get; set; }

        /// <summary>
        /// Input requirement description.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputDescription")]
        public string InputDescription{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TPM", this.TPM);
            this.SetParamSimple(map, prefix + "QPM", this.QPM);
            this.SetParamSimple(map, prefix + "MaxInputToken", this.MaxInputToken);
            this.SetParamSimple(map, prefix + "MaxOutputToken", this.MaxOutputToken);
            this.SetParamSimple(map, prefix + "ContextLength", this.ContextLength);
            this.SetParamSimple(map, prefix + "Concurrency", this.Concurrency);
            this.SetParamSimple(map, prefix + "InputDescription", this.InputDescription);
        }
    }
}

