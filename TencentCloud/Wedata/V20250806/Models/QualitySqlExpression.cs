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

namespace TencentCloud.Wedata.V20250806.Models
{
    using System.Collections.Generic;

    public class QualitySqlExpression : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// sql expression table name.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableExpressions")]
        public QualitySqlExpressionTable[] TableExpressions{ get; set; }

        /// <summary>
        /// sql expression field name.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamExpressions")]
        public string[] ParamExpressions{ get; set; }

        /// <summary>
        /// Add model detection class system template sql placeholder collection.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemTemplateExpressions")]
        public string[] SystemTemplateExpressions{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "TableExpressions.", this.TableExpressions);
            this.SetParamArraySimple(map, prefix + "ParamExpressions.", this.ParamExpressions);
            this.SetParamArraySimple(map, prefix + "SystemTemplateExpressions.", this.SystemTemplateExpressions);
        }
    }
}

