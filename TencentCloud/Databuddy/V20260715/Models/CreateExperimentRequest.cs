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

    public class CreateExperimentRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Workspace ID (required), which can be obtained through the ListWorkspaces API.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>Experiment name (required), unique within the same workspace</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Experiment type (required). Valid values: MACHINE_LEARNING (machine learning) / CLASSIFICATION (classification) / REGRESSION (regression) / FORECASTING (time series forecasting) / AGENT (agent). If any other value is passed, InvalidParameter.ExperimentTypeInvalid will be returned.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>Experiment description (optional). Recommended length: no more than 1024 characters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Folder node ID in the Studio directory tree, that is, the directory node where the experiment is located. It can be obtained through the ListFiles API.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StudioId")]
        public string StudioId{ get; set; }

        /// <summary>
        /// <p>List of experiment tags (optional). Both keys and values are strings.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public ExperimentTag[] Tags{ get; set; }

        /// <summary>
        /// <p>AutoML configuration (optional, required only when Type is CLASSIFICATION/REGRESSION/FORECASTING), including evaluation metrics, search space, maximum runtime/trials/concurrency, etc.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoMlConf")]
        public AutoMlConf AutoMlConf{ get; set; }

        /// <summary>
        /// <p>Training data configuration (optional, required only for AutoML experiments), specifying the training data table (in the Catalog.Schema.Table format) and the target label column.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrainingData")]
        public TrainingData TrainingData{ get; set; }

        /// <summary>
        /// <p>Compute resource group ID (optional), specifying the compute resources used for experiment running. It can be obtained through the ListComputeResourceOptions API.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupId")]
        public string ResourceGroupId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "StudioId", this.StudioId);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamObj(map, prefix + "AutoMlConf.", this.AutoMlConf);
            this.SetParamObj(map, prefix + "TrainingData.", this.TrainingData);
            this.SetParamSimple(map, prefix + "ResourceGroupId", this.ResourceGroupId);
        }
    }
}

