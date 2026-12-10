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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class AutoMlConf : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Evaluation metrics: acc/auc/f1/mse/mae/rmse.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationMetric")]
        public string EvaluationMetric{ get; set; }

        /// <summary>
        /// List of search spaces.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SearchSpace")]
        public string[] SearchSpace{ get; set; }

        /// <summary>
        /// Maximum runtime in minutes. Default value: 60.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxRuntimeMinutes")]
        public long? MaxRuntimeMinutes{ get; set; }

        /// <summary>
        /// Maximum number of runs. Default value: 100.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxRunCount")]
        public long? MaxRunCount{ get; set; }

        /// <summary>
        /// Maximum concurrent runs. Default value: 1. Maximum value: 100.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxConcurrency")]
        public long? MaxConcurrency{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EvaluationMetric", this.EvaluationMetric);
            this.SetParamArraySimple(map, prefix + "SearchSpace.", this.SearchSpace);
            this.SetParamSimple(map, prefix + "MaxRuntimeMinutes", this.MaxRuntimeMinutes);
            this.SetParamSimple(map, prefix + "MaxRunCount", this.MaxRunCount);
            this.SetParamSimple(map, prefix + "MaxConcurrency", this.MaxConcurrency);
        }
    }
}

