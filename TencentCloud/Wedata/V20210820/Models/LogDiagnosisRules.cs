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

namespace TencentCloud.Wedata.V20210820.Models
{
    using System.Collections.Generic;

    public class LogDiagnosisRules : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }

        /// <summary>
        /// <p>errorCode</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorCode")]
        public long? ErrorCode{ get; set; }

        /// <summary>
        /// <p>createTime</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>lastUpdate</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastUpdate")]
        public string LastUpdate{ get; set; }

        /// <summary>
        /// <p>owner</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Owner")]
        public string Owner{ get; set; }

        /// <summary>
        /// <p>Exception summary</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorTitle")]
        public string ErrorTitle{ get; set; }

        /// <summary>
        /// <p>Exception keyword</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorMessage")]
        public string ErrorMessage{ get; set; }

        /// <summary>
        /// <p>Exception cause</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorReason")]
        public string ErrorReason{ get; set; }

        /// <summary>
        /// <p>Solution</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorSolution")]
        public string ErrorSolution{ get; set; }

        /// <summary>
        /// <p>Display order</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorOrder")]
        public string ErrorOrder{ get; set; }

        /// <summary>
        /// <p>Example</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorExample")]
        public string ErrorExample{ get; set; }

        /// <summary>
        /// <p>Extended description</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtToolsUrl")]
        public string ExtToolsUrl{ get; set; }

        /// <summary>
        /// <p>Exception level</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorLevel")]
        public string ErrorLevel{ get; set; }

        /// <summary>
        /// <p>Exception type: user/system</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorTypeAggregation")]
        public string ErrorTypeAggregation{ get; set; }

        /// <summary>
        /// <p>Exception system type</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorSystem")]
        public string ErrorSystem{ get; set; }

        /// <summary>
        /// <p>Exception log source</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorLogSystem")]
        public string ErrorLogSystem{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "ErrorCode", this.ErrorCode);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "LastUpdate", this.LastUpdate);
            this.SetParamSimple(map, prefix + "Owner", this.Owner);
            this.SetParamSimple(map, prefix + "ErrorTitle", this.ErrorTitle);
            this.SetParamSimple(map, prefix + "ErrorMessage", this.ErrorMessage);
            this.SetParamSimple(map, prefix + "ErrorReason", this.ErrorReason);
            this.SetParamSimple(map, prefix + "ErrorSolution", this.ErrorSolution);
            this.SetParamSimple(map, prefix + "ErrorOrder", this.ErrorOrder);
            this.SetParamSimple(map, prefix + "ErrorExample", this.ErrorExample);
            this.SetParamSimple(map, prefix + "ExtToolsUrl", this.ExtToolsUrl);
            this.SetParamSimple(map, prefix + "ErrorLevel", this.ErrorLevel);
            this.SetParamSimple(map, prefix + "ErrorTypeAggregation", this.ErrorTypeAggregation);
            this.SetParamSimple(map, prefix + "ErrorSystem", this.ErrorSystem);
            this.SetParamSimple(map, prefix + "ErrorLogSystem", this.ErrorLogSystem);
        }
    }
}

