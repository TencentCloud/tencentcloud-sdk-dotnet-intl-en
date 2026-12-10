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

    public class TrainingData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Catalog name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Catalog")]
        public string Catalog{ get; set; }

        /// <summary>
        /// Schema name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Schema")]
        public string Schema{ get; set; }

        /// <summary>
        /// Table name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Table")]
        public string Table{ get; set; }

        /// <summary>
        /// Target label column
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetLabel")]
        public Label TargetLabel{ get; set; }

        /// <summary>
        /// Ignored columns
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiscardedLabels")]
        public Label[] DiscardedLabels{ get; set; }

        /// <summary>
        /// Prediction column
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PredictionLabel")]
        public Label PredictionLabel{ get; set; }

        /// <summary>
        /// Time interval unit
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationInterval")]
        public string EvaluationInterval{ get; set; }

        /// <summary>
        /// Time series step size
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ForecastHorizon")]
        public long? ForecastHorizon{ get; set; }

        /// <summary>
        /// Result set Catalog name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageCatalog")]
        public string StorageCatalog{ get; set; }

        /// <summary>
        /// Result set Schema name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageSchema")]
        public string StorageSchema{ get; set; }

        /// <summary>
        /// Result set Table name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageTable")]
        public string StorageTable{ get; set; }

        /// <summary>
        /// Selected columns
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SelectedLabels")]
        public Label[] SelectedLabels{ get; set; }

        /// <summary>
        /// Feature lookup configuration
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FeatureLookup")]
        public FeatureLookup[] FeatureLookup{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Catalog", this.Catalog);
            this.SetParamSimple(map, prefix + "Schema", this.Schema);
            this.SetParamSimple(map, prefix + "Table", this.Table);
            this.SetParamObj(map, prefix + "TargetLabel.", this.TargetLabel);
            this.SetParamArrayObj(map, prefix + "DiscardedLabels.", this.DiscardedLabels);
            this.SetParamObj(map, prefix + "PredictionLabel.", this.PredictionLabel);
            this.SetParamSimple(map, prefix + "EvaluationInterval", this.EvaluationInterval);
            this.SetParamSimple(map, prefix + "ForecastHorizon", this.ForecastHorizon);
            this.SetParamSimple(map, prefix + "StorageCatalog", this.StorageCatalog);
            this.SetParamSimple(map, prefix + "StorageSchema", this.StorageSchema);
            this.SetParamSimple(map, prefix + "StorageTable", this.StorageTable);
            this.SetParamArrayObj(map, prefix + "SelectedLabels.", this.SelectedLabels);
            this.SetParamArrayObj(map, prefix + "FeatureLookup.", this.FeatureLookup);
        }
    }
}

